using System.Collections.Concurrent;
using System.Globalization;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using LibraryManagement.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Api.Services;

public class RagBookSource
{
    public int BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int AvailableCopies { get; set; }
    public int TotalCopies { get; set; }
    public string? Location { get; set; }
    public double Score { get; set; }
}

public class RagAskResponse
{
    public string Answer { get; set; } = string.Empty;
    public List<RagBookSource> Sources { get; set; } = new();
}

public interface IRagService
{
    Task<int> ReindexBooksAsync(CancellationToken cancellationToken = default);
    Task<RagAskResponse> AskAsync(string question, int topK = 5, CancellationToken cancellationToken = default);
}

public class RagService : IRagService
{
    private const string GeminiClientName = "Gemini";
    private const int DefaultEmbeddingDimensions = 768;
    private const int EmbedBatchSize = 16;

    private static readonly ConcurrentDictionary<int, IndexedBook> Index = new();
    private static readonly SemaphoreSlim IndexLock = new(1, 1);
    private static readonly JsonSerializerOptions PersistJson = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    private static readonly HashSet<string> Stopwords = new(StringComparer.OrdinalIgnoreCase)
    {
        "cho", "toi", "toi", "mot", "cua", "va", "hoac", "trong", "thu", "vien", "sach",
        "cuon", "hay", "nao", "gi", "ve", "the", "loai", "dang", "co", "san", "de", "muon",
        "xin", "vui", "long", "goi", "y", "tim", "hoi", "thong", "tin", "la", "nhung", "cac",
        "duoc", "khong", "nhe", "ban", "minh", "toi", "em", "anh"
    };

    private readonly AppDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<RagService> _logger;

    private class IndexedBook
    {
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public int PublishYear { get; set; }
        public string Description { get; set; } = string.Empty;
        public string SemanticText { get; set; } = string.Empty;
        public string ContentHash { get; set; } = string.Empty;
        public string SearchBlob { get; set; } = string.Empty;
        public float[] Embedding { get; set; } = Array.Empty<float>();
    }

    private class PersistedIndex
    {
        public string Model { get; set; } = string.Empty;
        public int Dimensions { get; set; }
        public List<PersistedItem> Items { get; set; } = new();
    }

    private class PersistedItem
    {
        public int BookId { get; set; }
        public string ContentHash { get; set; } = string.Empty;
        public float[] Embedding { get; set; } = Array.Empty<float>();
    }

    public RagService(
        AppDbContext context,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        IHostEnvironment environment,
        ILogger<RagService> logger)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _environment = environment;
        _logger = logger;
    }

    private string? GetApiKey()
    {
        var key = _configuration["Gemini:ApiKey"];
        if (!string.IsNullOrWhiteSpace(key)) return key.Trim();
        var envKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        return string.IsNullOrWhiteSpace(envKey) ? null : envKey.Trim();
    }

    private string GetChatModel() => _configuration["Gemini:ChatModel"] ?? "gemini-3.5-flash-lite";
    private string GetEmbeddingModel() => _configuration["Gemini:EmbeddingModel"] ?? "gemini-embedding-001";
    private int GetEmbeddingDimensions() =>
        _configuration.GetValue("Gemini:EmbeddingDimensions", DefaultEmbeddingDimensions);
    private double GetMinRelevanceScore() =>
        _configuration.GetValue("Gemini:MinRelevanceScore", 0.38);
    private string IndexFilePath => Path.Combine(_environment.ContentRootPath, "rag-index.json");

    public async Task<int> ReindexBooksAsync(CancellationToken cancellationToken = default)
    {
        var apiKey = GetApiKey();
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("Chưa cấu hình Gemini:ApiKey hoặc biến môi trường GEMINI_API_KEY.");

        await IndexLock.WaitAsync(cancellationToken);
        try
        {
            return await ReindexUnlockedAsync(apiKey, cancellationToken);
        }
        finally
        {
            IndexLock.Release();
        }
    }

    public async Task<RagAskResponse> AskAsync(string question, int topK = 5, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(question))
            return new RagAskResponse { Answer = "Vui lòng nhập câu hỏi của bạn." };

        var normalizedQ = question.Trim().ToLowerInvariant();
        if (normalizedQ.Contains("quét mã") || normalizedQ.Contains("quy định") || normalizedQ.Contains("nghiệp vụ"))
        {
            return new RagAskResponse
            {
                Answer = """
                **Hướng dẫn nghiệp vụ quét mã & Quy định thư viện Libria:**

                **1. Quy trình quét mã Mượn - Trả tại quầy:**
                - **Bước 1 (Kiểm tra thẻ):** Quét hoặc nhập mã thẻ độc giả (VD: `DG2026001`) ở mục *Mượn - Trả* để kiểm tra trạng thái thẻ, hạn mức và nợ phạt.
                - **Bước 2 (Quét mã sách):** Quét hoặc nhập mã vạch bản sao sách (VD: `BC-CC001`) để thêm vào giỏ mượn.
                - **Bước 3 (Xác nhận):** Bấm **Xác Nhận Lập Phiếu Mượn** để hoàn tất; khi trả sách, chuyển sang tab **Xử Lý Trả Sách & Thu Phạt** và quét mã vạch sách cần trả.

                **2. Quy định thư viện:**
                - **Hạn mức mượn:** Học sinh tối đa **3 cuốn**, Giáo viên tối đa **5 cuốn**.
                - **Thời hạn mượn:** Tối đa **14 ngày** kể từ ngày lập phiếu.
                - **Phí phạt trễ hạn:** **5.000 đ/ngày/cuốn** nếu trả quá hạn (hoặc bồi thường theo tình trạng sách nếu hư hỏng/mất).
                - **Điều kiện mượn:** Thẻ phải ở trạng thái *Hoạt động*, còn hạn sử dụng, chưa vượt hạn mức và không có nợ phạt chưa thanh toán.
                """
            };
        }

        var apiKey = GetApiKey();
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return new RagAskResponse
            {
                Answer = "Hệ thống chưa được cấu hình Gemini API Key. Vui lòng thêm Gemini:ApiKey hoặc đặt biến môi trường GEMINI_API_KEY rồi thử lại."
            };
        }

        if (Index.IsEmpty)
            await EnsureIndexLoadedAsync(apiKey, cancellationToken);

        if (Index.IsEmpty)
            await ReindexBooksAsync(cancellationToken);

        if (Index.IsEmpty)
        {
            return new RagAskResponse
            {
                Answer = "Thư viện hiện chưa có dữ liệu sách nào để tra cứu."
            };
        }

        var liveStock = await LoadLiveStockAsync(cancellationToken);
        var queryEmbedding = await GetEmbeddingAsync(question, apiKey, "RETRIEVAL_QUERY", null, cancellationToken);
        var queryTokens = Tokenize(question);
        var wantsAvailable = MentionsAvailability(question);
        var isBroadRecommend = IsBroadRecommendation(question);
        var k = Math.Clamp(topK, 1, 8);

        var ranked = Index.Values
            .Select(book =>
            {
                liveStock.TryGetValue(book.BookId, out var stock);
                var semantic = CosineSimilarity(queryEmbedding, book.Embedding);
                var lexical = LexicalScore(queryTokens, book.SearchBlob);
                var hybrid = 0.68 * semantic + 0.32 * lexical;
                if (wantsAvailable && stock.Available > 0)
                    hybrid += 0.04;
                return new RankedBook(book, stock, semantic, lexical, hybrid);
            })
            .OrderByDescending(x => x.Hybrid)
            .ToList();

        var minScore = GetMinRelevanceScore();
        var topScore = ranked.Count == 0 ? 0 : ranked[0].Hybrid;
        var selected = ranked
            .Where(x => x.Hybrid >= minScore)
            .Where(x => x.Hybrid >= topScore - 0.12 || x.Lexical >= 0.6)
            .Take(k)
            .ToList();

        if (selected.Count == 0 && isBroadRecommend)
            selected = ranked.Take(Math.Min(3, k)).ToList();

        if (wantsAvailable)
        {
            var availableOnly = selected.Where(x => x.Stock.Available > 0).ToList();
            if (availableOnly.Count > 0)
                selected = availableOnly;
        }

        var contextBuilder = new StringBuilder();
        if (selected.Count == 0)
        {
            contextBuilder.AppendLine("(Không có đầu sách nào đủ liên quan trong chỉ mục.)");
        }
        else
        {
            foreach (var item in selected)
            {
                var location = string.IsNullOrWhiteSpace(item.Stock.Location) ? "Chưa xếp kệ" : item.Stock.Location;
                contextBuilder.AppendLine(
                    $"- [ID:{item.Book.BookId}] {item.Book.Title} | Tác giả: {item.Book.Author} | Thể loại: {item.Book.Category} | NXB: {item.Book.Publisher} ({item.Book.PublishYear}) | Mô tả: {item.Book.Description} | Tồn kho hiện tại: {item.Stock.Available}/{item.Stock.Total} bản sẵn sàng tại {location}.");
            }
        }

        var prompt = $"""
Câu hỏi của độc giả: {question}

Dữ liệu sách được truy xuất từ thư viện (duy nhất nguồn sự thật):
{contextBuilder}
""";

        var answer = await GenerateChatResponseAsync(prompt, selected.Count == 0, apiKey, cancellationToken);

        return new RagAskResponse
        {
            Answer = answer,
            Sources = selected.Select(x => new RagBookSource
            {
                BookId = x.Book.BookId,
                Title = x.Book.Title,
                Author = x.Book.Author,
                Category = x.Book.Category,
                AvailableCopies = x.Stock.Available,
                TotalCopies = x.Stock.Total,
                Location = x.Stock.Location,
                Score = Math.Round(x.Hybrid, 4)
            }).ToList()
        };
    }

    private async Task EnsureIndexLoadedAsync(string apiKey, CancellationToken cancellationToken)
    {
        await IndexLock.WaitAsync(cancellationToken);
        try
        {
            var hydrated = Index.Values.Any(v => !string.IsNullOrWhiteSpace(v.Title) && v.Embedding.Length > 0);
            if (hydrated) return;
            await ReindexUnlockedAsync(apiKey, cancellationToken);
        }
        finally
        {
            IndexLock.Release();
        }
    }

    private async Task<int> ReindexUnlockedAsync(string apiKey, CancellationToken cancellationToken)
    {
        var books = await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .Include(b => b.Publisher)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        LoadPersistedEmbeddings();

        var snapshots = books.Select(b =>
        {
            var author = b.Author?.AuthorName ?? "Không rõ";
            var category = b.Category?.CategoryName ?? "Chưa phân loại";
            var publisher = b.Publisher?.PublisherName ?? "Không rõ";
            var desc = string.IsNullOrWhiteSpace(b.Description) ? "Không có mô tả." : b.Description.Trim();
            var semantic =
                $"Tiêu đề: {b.Title}. Tác giả: {author}. Thể loại: {category}. Nhà xuất bản: {publisher}. Năm xuất bản: {b.PublishYear}. Mô tả: {desc}.";
            return new IndexedBook
            {
                BookId = b.BookId,
                Title = b.Title,
                Author = author,
                Category = category,
                Publisher = publisher,
                PublishYear = b.PublishYear,
                Description = desc,
                SemanticText = semantic,
                ContentHash = HashText(semantic),
                SearchBlob = Fold($"{b.Title} {author} {category} {publisher} {desc}")
            };
        }).ToList();

        var keepIds = snapshots.Select(s => s.BookId).ToHashSet();
        foreach (var stale in Index.Keys.Where(id => !keepIds.Contains(id)).ToList())
            Index.TryRemove(stale, out _);

        var toEmbed = snapshots
            .Where(s => !Index.TryGetValue(s.BookId, out var existing)
                        || existing.ContentHash != s.ContentHash
                        || existing.Embedding.Length == 0)
            .ToList();

        if (toEmbed.Count > 0)
        {
            var embeddings = await GetEmbeddingsBatchAsync(
                toEmbed.Select(x => (x.SemanticText, x.Title)).ToList(),
                apiKey,
                cancellationToken);

            for (var i = 0; i < toEmbed.Count; i++)
            {
                toEmbed[i].Embedding = embeddings[i];
                Index[toEmbed[i].BookId] = toEmbed[i];
            }
        }

        foreach (var snap in snapshots)
        {
            if (Index.TryGetValue(snap.BookId, out var indexed) && indexed.Embedding.Length > 0 && indexed.ContentHash == snap.ContentHash)
            {
                snap.Embedding = indexed.Embedding;
                Index[snap.BookId] = snap;
            }
        }

        SavePersistedEmbeddings();
        return Index.Count;
    }

    private async Task<Dictionary<int, StockInfo>> LoadLiveStockAsync(CancellationToken cancellationToken)
    {
        var copies = await _context.BookCopies
            .AsNoTracking()
            .Select(c => new { c.BookId, c.Status, c.Location })
            .ToListAsync(cancellationToken);

        return copies
            .GroupBy(c => c.BookId)
            .ToDictionary(
                g => g.Key,
                g => new StockInfo(
                    g.Count(x => x.Status == "Sẵn sàng"),
                    g.Count(),
                    g.Select(x => x.Location).FirstOrDefault(l => !string.IsNullOrWhiteSpace(l)) ?? "Chưa xếp kệ"));
    }

    private void LoadPersistedEmbeddings()
    {
        try
        {
            if (!File.Exists(IndexFilePath)) return;
            var json = File.ReadAllText(IndexFilePath);
            var stored = JsonSerializer.Deserialize<PersistedIndex>(json, PersistJson);
            if (stored == null) return;
            if (!string.Equals(stored.Model, GetEmbeddingModel(), StringComparison.OrdinalIgnoreCase)) return;
            if (stored.Dimensions != GetEmbeddingDimensions()) return;

            foreach (var item in stored.Items)
            {
                if (item.Embedding.Length != stored.Dimensions) continue;
                Index.AddOrUpdate(item.BookId, _ => new IndexedBook
                {
                    BookId = item.BookId,
                    ContentHash = item.ContentHash,
                    Embedding = item.Embedding
                }, (_, existing) =>
                {
                    existing.ContentHash = item.ContentHash;
                    existing.Embedding = item.Embedding;
                    return existing;
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Không đọc được rag-index.json, sẽ lập chỉ mục lại.");
        }
    }

    private void SavePersistedEmbeddings()
    {
        try
        {
            var payload = new PersistedIndex
            {
                Model = GetEmbeddingModel(),
                Dimensions = GetEmbeddingDimensions(),
                Items = Index.Values
                    .Where(x => x.Embedding.Length > 0)
                    .Select(x => new PersistedItem
                    {
                        BookId = x.BookId,
                        ContentHash = x.ContentHash,
                        Embedding = x.Embedding
                    })
                    .ToList()
            };
            File.WriteAllText(IndexFilePath, JsonSerializer.Serialize(payload, PersistJson));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Không ghi được rag-index.json.");
        }
    }

    private async Task<List<float[]>> GetEmbeddingsBatchAsync(
        List<(string Text, string Title)> items,
        string apiKey,
        CancellationToken cancellationToken)
    {
        var results = new List<float[]>(items.Count);
        for (var offset = 0; offset < items.Count; offset += EmbedBatchSize)
        {
            var chunk = items.Skip(offset).Take(EmbedBatchSize).ToList();
            try
            {
                var batch = await EmbedBatchAsync(chunk, apiKey, cancellationToken);
                results.AddRange(batch);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "batchEmbedContents thất bại, chuyển sang embed từng cuốn.");
                foreach (var item in chunk)
                    results.Add(await GetEmbeddingAsync(item.Text, apiKey, "RETRIEVAL_DOCUMENT", item.Title, cancellationToken));
            }
        }
        return results;
    }

    private async Task<List<float[]>> EmbedBatchAsync(
        List<(string Text, string Title)> chunk,
        string apiKey,
        CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient(GeminiClientName);
        var model = GetEmbeddingModel();
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:batchEmbedContents?key={apiKey}";
        var dim = GetEmbeddingDimensions();

        var payload = new
        {
            requests = chunk.Select(item => new
            {
                model = $"models/{model}",
                content = new { parts = new[] { new { text = item.Text } } },
                taskType = "RETRIEVAL_DOCUMENT",
                title = item.Title,
                outputDimensionality = dim
            }).ToArray()
        };

        using var response = await SendWithRetryAsync(() => client.PostAsJsonAsync(url, payload, cancellationToken), cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new InvalidOperationException($"Gemini batchEmbedContents {response.StatusCode}: {err}");
        }

        var json = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);
        var embeddings = json.GetProperty("embeddings");
        var list = new List<float[]>(embeddings.GetArrayLength());
        foreach (var emb in embeddings.EnumerateArray())
            list.Add(ReadValues(emb.GetProperty("values")));
        return list;
    }

    private async Task<float[]> GetEmbeddingAsync(
        string text,
        string apiKey,
        string taskType,
        string? title,
        CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient(GeminiClientName);
        var model = GetEmbeddingModel();
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:embedContent?key={apiKey}";

        object payload = string.IsNullOrWhiteSpace(title)
            ? new
            {
                model = $"models/{model}",
                content = new { parts = new[] { new { text } } },
                taskType,
                outputDimensionality = GetEmbeddingDimensions()
            }
            : new
            {
                model = $"models/{model}",
                content = new { parts = new[] { new { text } } },
                taskType,
                title,
                outputDimensionality = GetEmbeddingDimensions()
            };

        using var response = await SendWithRetryAsync(() => client.PostAsJsonAsync(url, payload, cancellationToken), cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("Gemini embedContent error: {Status} - {Body}", response.StatusCode, err);
            throw new InvalidOperationException($"Lỗi gọi Gemini Embedding API ({response.StatusCode}).");
        }

        var json = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);
        return ReadValues(json.GetProperty("embedding").GetProperty("values"));
    }

    private async Task<string> GenerateChatResponseAsync(
        string prompt,
        bool noSources,
        string apiKey,
        CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient(GeminiClientName);
        var model = GetChatModel();
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

        var system = noSources
            ? """
Bạn là trợ lý thư viện Libria. Không có đầu sách liên quan trong kết quả truy xuất.
Hãy nói rõ bằng tiếng Việt rằng hiện chưa tìm thấy sách phù hợp trong kho, và gợi ý độc giả hỏi theo thể loại, tác giả hoặc tên sách khác. Không bịa sách.
"""
            : """
Bạn là trợ lý thư viện Libria. Chỉ được dùng dữ liệu sách đã truy xuất.
Trả lời tiếng Việt, ngắn gọn, thân thiện. Khi gợi ý sách: nêu tên, tác giả, thể loại, số bản sẵn sàng và vị trí kệ.
Nếu sách không còn bản sẵn sàng, nói rõ. Không bịa thông tin ngoài dữ liệu.
""";

        var payload = new
        {
            systemInstruction = new
            {
                parts = new[] { new { text = system } }
            },
            contents = new[]
            {
                new { parts = new[] { new { text = prompt } } }
            },
            generationConfig = new
            {
                temperature = 0.25,
                maxOutputTokens = 700
            }
        };

        using var response = await SendWithRetryAsync(() => client.PostAsJsonAsync(url, payload, cancellationToken), cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("Gemini generateContent error: {Status} - {Body}", response.StatusCode, err);
            throw new InvalidOperationException($"Lỗi gọi Gemini Chat API ({response.StatusCode}).");
        }

        var json = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);
        if (json.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
        {
            if (candidates[0].TryGetProperty("content", out var content) &&
                content.TryGetProperty("parts", out var parts) &&
                parts.GetArrayLength() > 0 &&
                parts[0].TryGetProperty("text", out var textEl))
            {
                return textEl.GetString() ?? string.Empty;
            }
        }

        return "Xin lỗi, tôi chưa thể tạo câu trả lời lúc này.";
    }

    private async Task<HttpResponseMessage> SendWithRetryAsync(
        Func<Task<HttpResponseMessage>> send,
        CancellationToken cancellationToken)
    {
        HttpResponseMessage? last = null;
        for (var attempt = 0; attempt < 3; attempt++)
        {
            last?.Dispose();
            last = await send();
            if ((int)last.StatusCode != 429 && (int)last.StatusCode < 500)
                return last;

            await Task.Delay(TimeSpan.FromMilliseconds(400 * (attempt + 1)), cancellationToken);
        }
        return last!;
    }

    private static float[] ReadValues(JsonElement values)
    {
        var result = new float[values.GetArrayLength()];
        var i = 0;
        foreach (var v in values.EnumerateArray())
            result[i++] = v.GetSingle();
        return result;
    }

    private static double CosineSimilarity(float[] a, float[] b)
    {
        if (a.Length == 0 || b.Length == 0 || a.Length != b.Length) return 0;
        double dot = 0, normA = 0, normB = 0;
        for (var i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }
        var denom = Math.Sqrt(normA) * Math.Sqrt(normB);
        return denom == 0 ? 0 : dot / denom;
    }

    private static List<string> Tokenize(string text)
    {
        return Fold(text)
            .Split(new[] { ' ', ',', '.', ';', ':', '?', '!', '/', '-', '_' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(t => t.Length >= 2 && !Stopwords.Contains(t))
            .Distinct()
            .ToList();
    }

    private static double LexicalScore(List<string> queryTokens, string searchBlob)
    {
        if (queryTokens.Count == 0 || string.IsNullOrEmpty(searchBlob)) return 0;
        var hits = queryTokens.Count(t => searchBlob.Contains(t, StringComparison.Ordinal));
        return (double)hits / queryTokens.Count;
    }

    private static bool MentionsAvailability(string question)
    {
        var folded = Fold(question);
        return folded.Contains("san sang") || folded.Contains("con ban") || folded.Contains("muon ngay")
               || folded.Contains("co the muon") || folded.Contains("dang co");
    }

    private static bool IsBroadRecommendation(string question)
    {
        var folded = Fold(question);
        return folded.Contains("goi y") || folded.Contains("doc gi") || folded.Contains("sach hay")
               || folded.Contains("de xuat") || folded.Contains("gioi thieu");
    }

    private static string Fold(string input)
    {
        var normalized = input.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);
        foreach (var c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            sb.Append(c is 'đ' or 'Đ' ? 'd' : c);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    private static string HashText(string text)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(text));
        return Convert.ToHexString(bytes);
    }

    private readonly record struct StockInfo(int Available, int Total, string Location);

    private sealed record RankedBook(IndexedBook Book, StockInfo Stock, double Semantic, double Lexical, double Hybrid);
}
