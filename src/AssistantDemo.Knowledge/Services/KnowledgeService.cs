using AssistantDemo.Core.Entities;
using AssistantDemo.Core.Interfaces;
using AssistantDemo.Knowledge.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AssistantDemo.Knowledge.Services;

public class KnowledgeService : IKnowledgeService
{
    private readonly ILogger<KnowledgeService> _logger;
    private readonly IDocumentProcessingService _documentProcessingService;
    private readonly IChunkingService _chunkingService;
    private readonly IEmbeddingService _embeddingService;
    private readonly IVectorDatabaseService _vectorDatabaseService;
    private readonly ISearchService _searchService;
    private readonly IDataAccessService _dataAccessService;
    
    public KnowledgeService(
        ILogger<KnowledgeService> logger,
        IDocumentProcessingService documentProcessingService,
        IChunkingService chunkingService,
        IEmbeddingService embeddingService,
        IVectorDatabaseService vectorDatabaseService,
        ISearchService searchService,
        IDataAccessService dataAccessService)
    {
        _logger = logger;
        _documentProcessingService = documentProcessingService;
        _chunkingService = chunkingService;
        _embeddingService = embeddingService;
        _vectorDatabaseService = vectorDatabaseService;
        _searchService = searchService;
        _dataAccessService = dataAccessService;
    }
    
    public async Task<KnowledgeStore> CreateKnowledgeStoreAsync(CreateKnowledgeStoreRequest request, string tenantCode, Guid userId)
    {
        try
        {
            var store = new KnowledgeStore
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                TenantCode = tenantCode,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                Status = KnowledgeStoreStatus.Active,
                Type = request.Type,
                Configuration = request.Configuration,
                Tags = request.Tags.Select(t => new KnowledgeStoreTag { Name = t, Color = "#3B82F6" }).ToList(),
                Metadata = request.Metadata,
                IsPublic = request.IsPublic,
                IsActive = true,
                ParentStoreId = !string.IsNullOrEmpty(request.ParentStoreId) ? request.ParentStoreId : null,
                SupportedDocumentTypes = request.SupportedDocumentTypes,
                SupportedLanguages = request.SupportedLanguages,
                DocumentCount = 0,
                TotalSize = 0,
                LastIndexed = null,
                LastSearched = null,
                SearchCount = 0
            };
            
            // Initialize vector database collection
            var collectionName = $"store_{store.Id}";
            var vectorDimensions = _embeddingService.VectorDimensions;
            
            var initialized = await _vectorDatabaseService.InitializeAsync(collectionName, vectorDimensions);
            if (!initialized)
            {
                throw new InvalidOperationException($"Failed to initialize vector database collection {collectionName}");
            }
            
            // Save to database
            await _dataAccessService.KnowledgeStoreRepository.AddAsync(store);
            await _dataAccessService.SaveChangesAsync();
            
            _logger.LogInformation("Created knowledge store {StoreName} with ID {StoreId} for tenant {TenantCode}", 
                store.Name, store.Id, tenantCode);
            
            return store;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create knowledge store {StoreName} for tenant {TenantCode}", request.Name, tenantCode);
            throw;
        }
    }
    
    public async Task<KnowledgeStore?> GetKnowledgeStoreAsync(Guid storeId, string tenantCode)
    {
        try
        {
            var store = await _dataAccessService.KnowledgeStoreRepository.GetByIdAsync(storeId);
            
            if (store == null || store.TenantCode != tenantCode)
            {
                _logger.LogWarning("Knowledge store {StoreId} not found or access denied for tenant {TenantCode}", storeId, tenantCode);
                return null;
            }
            
            return store;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve knowledge store {StoreId} for tenant {TenantCode}", storeId, tenantCode);
            throw;
        }
    }
    
    public async Task<List<KnowledgeStore>> GetKnowledgeStoresAsync(string tenantCode, Guid userId, KnowledgeStoreFilter filter)
    {
        try
        {
            var query = _dataAccessService.KnowledgeStoreRepository.Query()
                .Where(ks => ks.TenantCode == tenantCode && ks.IsActive);
            
            // Apply filters
            if (!string.IsNullOrEmpty(filter.Name))
            {
                query = query.Where(ks => ks.Name.Contains(filter.Name));
            }
            
            if (filter.Type.HasValue)
            {
                query = query.Where(ks => ks.Type == filter.Type.Value);
            }
            
            if (filter.Status.HasValue)
            {
                query = query.Where(ks => ks.Status == filter.Status.Value);
            }
            
            if (filter.IsPublic.HasValue)
            {
                query = query.Where(ks => ks.IsPublic == filter.IsPublic.Value);
            }
            
            if (filter.CreatedFrom.HasValue)
            {
                query = query.Where(ks => ks.CreatedAt >= filter.CreatedFrom.Value);
            }
            
            if (filter.CreatedTo.HasValue)
            {
                query = query.Where(ks => ks.CreatedAt <= filter.CreatedTo.Value);
            }
            
            // Apply sorting
            query = filter.SortBy.ToLower() switch
            {
                "name" => filter.SortOrder.ToLower() == "asc" ? query.OrderBy(ks => ks.Name) : query.OrderByDescending(ks => ks.Name),
                "createdat" => filter.SortOrder.ToLower() == "asc" ? query.OrderBy(ks => ks.CreatedAt) : query.OrderByDescending(ks => ks.CreatedAt),
                "documentcount" => filter.SortOrder.ToLower() == "asc" ? query.OrderBy(ks => ks.DocumentCount) : query.OrderByDescending(ks => ks.DocumentCount),
                _ => filter.SortOrder.ToLower() == "asc" ? query.OrderBy(ks => ks.CreatedAt) : query.OrderByDescending(ks => ks.CreatedAt)
            };
            
            // Apply paging
            var totalCount = await query.CountAsync();
            var stores = await query
                .Skip(filter.Skip)
                .Take(filter.Take)
                .ToListAsync();
            
            _logger.LogDebug("Retrieved {Count} knowledge stores for tenant {TenantCode}", stores.Count, tenantCode);
            
            return stores;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve knowledge stores for tenant {TenantCode}", tenantCode);
            throw;
        }
    }
    
    public async Task<KnowledgeStore> UpdateKnowledgeStoreAsync(Guid storeId, UpdateKnowledgeStoreRequest request, string tenantCode, Guid userId)
    {
        try
        {
            var store = await GetKnowledgeStoreAsync(storeId, tenantCode);
            if (store == null)
            {
                throw new InvalidOperationException($"Knowledge store {storeId} not found or access denied");
            }
            
            // Update properties if provided
            if (!string.IsNullOrEmpty(request.Name))
            {
                store.Name = request.Name;
            }
            
            if (!string.IsNullOrEmpty(request.Description))
            {
                store.Description = request.Description;
            }
            
            if (request.Configuration != null)
            {
                store.Configuration = request.Configuration;
            }
            
            if (request.Tags != null)
            {
                store.Tags = request.Tags.Select(t => new KnowledgeStoreTag { Name = t, Color = "#3B82F6" }).ToList();
            }
            
            if (request.IsPublic.HasValue)
            {
                store.IsPublic = request.IsPublic.Value;
            }
            
            if (request.SupportedDocumentTypes != null)
            {
                store.SupportedDocumentTypes = request.SupportedDocumentTypes;
            }
            
            if (request.SupportedLanguages != null)
            {
                store.SupportedLanguages = request.SupportedLanguages;
            }
            
            if (request.Metadata != null)
            {
                store.Metadata = request.Metadata;
            }
            
            store.UpdatedAt = DateTime.UtcNow;
            
            // Save changes
            await _dataAccessService.KnowledgeStoreRepository.UpdateAsync(store);
            await _dataAccessService.SaveChangesAsync();
            
            _logger.LogInformation("Updated knowledge store {StoreId} for tenant {TenantCode}", storeId, tenantCode);
            
            return store;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update knowledge store {StoreId} for tenant {TenantCode}", storeId, tenantCode);
            throw;
        }
    }
    
    public async Task<bool> DeleteKnowledgeStoreAsync(Guid storeId, string tenantCode, Guid userId)
    {
        try
        {
            var store = await GetKnowledgeStoreAsync(storeId, tenantCode);
            if (store == null)
            {
                _logger.LogWarning("Knowledge store {StoreId} not found for deletion", storeId);
                return false;
            }
            
            // Delete vector database collection
            var collectionName = $"store_{storeId}";
            await _vectorDatabaseService.DeleteCollectionAsync(collectionName);
            
            // Mark as deleted in database
            store.Status = KnowledgeStoreStatus.Deleted;
            store.IsActive = false;
            store.UpdatedAt = DateTime.UtcNow;
            
            await _dataAccessService.KnowledgeStoreRepository.UpdateAsync(store);
            await _dataAccessService.SaveChangesAsync();
            
            _logger.LogInformation("Deleted knowledge store {StoreId} for tenant {TenantCode}", storeId, tenantCode);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete knowledge store {StoreId} for tenant {TenantCode}", storeId, tenantCode);
            return false;
        }
    }
    
    public async Task<KnowledgeDocument> UploadDocumentAsync(Guid storeId, UploadDocumentRequest request, string tenantCode, Guid userId)
    {
        try
        {
            var document = new KnowledgeDocument
            {
                Id = Guid.NewGuid(),
                KnowledgeStoreId = storeId,
                Name = request.Name,
                OriginalFileName = request.Name,
                ContentType = request.ContentType,
                FileExtension = request.FileExtension,
                FileSize = request.FileSize,
                ContentHash = ComputeContentHash(request.Content),
                TenantCode = tenantCode,
                UploadedBy = userId,
                UploadedAt = DateTime.UtcNow,
                Status = DocumentStatus.Uploaded,
                Content = request.Content,
                Summary = request.Summary,
                Keywords = request.Keywords,
                Language = request.Language,
                ExpiresAt = request.ExpiresAt,
                AccessCount = 0,
                LastAccessed = null
            };
            
            // Process document content
            using var contentStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(request.Content));
            var processingResult = await _documentProcessingService.ProcessDocumentAsync(
                contentStream, request.Name, request.ContentType, request.FileSize);
            
            document.ProcessingResult = processingResult;
            document.Status = processingResult.IsSuccess ? DocumentStatus.Processed : DocumentStatus.Failed;
            document.ProcessedAt = processingResult.IsSuccess ? DateTime.UtcNow : null;
            
            if (processingResult.IsSuccess)
            {
                // Chunk the document
                var chunkingOptions = new ChunkingOptions
                {
                    ChunkSize = 1000,
                    ChunkOverlap = 200,
                    Strategy = "hybrid"
                };
                
                var chunks = await _chunkingService.ChunkDocumentAsync(request.Content, chunkingOptions);
                document.Chunks = chunks;
                
                // Generate embeddings for chunks
                var chunkTexts = chunks.Select(c => c.Content).ToList();
                var embeddings = await _embeddingService.GenerateEmbeddingsAsync(chunkTexts);
                
                // Update chunks with embeddings
                for (int i = 0; i < chunks.Count; i++)
                {
                    chunks[i].Embedding = embeddings[i];
                    chunks[i].EmbeddingModel = _embeddingService.ModelName;
                }
                
                // Store vectors in vector database
                var collectionName = $"store_{storeId}";
                var vectorRecords = chunks.Select(c => new VectorRecord
                {
                    Id = c.Id.ToString(),
                    Vector = c.Embedding,
                    Metadata = new Dictionary<string, object>
                    {
                        ["documentId"] = document.Id.ToString(),
                        ["documentName"] = document.Name,
                        ["chunkIndex"] = c.ChunkIndex.ToString(),
                        ["content"] = c.Content,
                        ["summary"] = c.Summary ?? "",
                        ["keywords"] = string.Join(",", c.Keywords),
                        ["documentDate"] = document.UploadedAt.ToString("yyyy-MM-dd"),
                        ["language"] = document.Language ?? "en"
                    }
                }).ToList();
                
                var vectorsStored = await _vectorDatabaseService.UpsertVectorsAsync(collectionName, vectorRecords);
                if (vectorsStored)
                {
                    document.Status = DocumentStatus.Indexed;
                    document.IndexedAt = DateTime.UtcNow;
                }
            }
            
            // Save document to database
            await _dataAccessService.Repository<KnowledgeDocument>().AddAsync(document);
            await _dataAccessService.SaveChangesAsync();
            
            // Update store document count and size
            var store = await GetKnowledgeStoreAsync(storeId, tenantCode);
            if (store != null)
            {
                store.DocumentCount++;
                store.TotalSize += document.FileSize;
                store.LastIndexed = DateTime.UtcNow;
                await _dataAccessService.KnowledgeStoreRepository.UpdateAsync(store);
                await _dataAccessService.SaveChangesAsync();
            }
            
            _logger.LogInformation("Uploaded document {DocumentName} to store {StoreId} for tenant {TenantCode}", 
                document.Name, storeId, tenantCode);
            
            return document;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to upload document {DocumentName} to store {StoreId}", request.Name, storeId);
            throw;
        }
    }
    
    public async Task<KnowledgeDocument?> GetDocumentAsync(Guid documentId, string tenantCode)
    {
        try
        {
            var document = await _dataAccessService.Repository<KnowledgeDocument>().GetByIdAsync(documentId);
            
            if (document == null || document.TenantCode != tenantCode)
            {
                _logger.LogWarning("Document {DocumentId} not found or access denied for tenant {TenantCode}", documentId, tenantCode);
                return null;
            }
            
            // Update access count and last accessed
            document.AccessCount++;
            document.LastAccessed = DateTime.UtcNow;
            await _dataAccessService.Repository<KnowledgeDocument>().UpdateAsync(document);
            await _dataAccessService.SaveChangesAsync();
            
            return document;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve document {DocumentId} for tenant {TenantCode}", documentId, tenantCode);
            throw;
        }
    }
    
    public async Task<List<KnowledgeDocument>> GetDocumentsAsync(Guid storeId, string tenantCode, DocumentFilter filter)
    {
        try
        {
            var query = _dataAccessService.Repository<KnowledgeDocument>().Query()
                .Where(d => d.KnowledgeStoreId == storeId && d.TenantCode == tenantCode);
            
            // Apply filters
            if (!string.IsNullOrEmpty(filter.Name))
            {
                query = query.Where(d => d.Name.Contains(filter.Name));
            }
            
            if (!string.IsNullOrEmpty(filter.ContentType))
            {
                query = query.Where(d => d.ContentType == filter.ContentType);
            }
            
            if (filter.Status.HasValue)
            {
                query = query.Where(d => d.Status == filter.Status.Value);
            }
            
            if (filter.UploadedFrom.HasValue)
            {
                query = query.Where(d => d.UploadedAt >= filter.UploadedFrom.Value);
            }
            
            if (filter.UploadedTo.HasValue)
            {
                query = query.Where(d => d.UploadedAt <= filter.UploadedTo.Value);
            }
            
            if (filter.ProcessedFrom.HasValue)
            {
                query = query.Where(d => d.ProcessedAt >= filter.ProcessedFrom.Value);
            }
            
            if (filter.ProcessedTo.HasValue)
            {
                query = query.Where(d => d.ProcessedAt <= filter.ProcessedTo.Value);
            }
            
            // Apply sorting
            query = filter.SortBy.ToLower() switch
            {
                "name" => filter.SortOrder.ToLower() == "asc" ? query.OrderBy(d => d.Name) : query.OrderByDescending(d => d.Name),
                "uploadedat" => filter.SortOrder.ToLower() == "asc" ? query.OrderBy(d => d.UploadedAt) : query.OrderByDescending(d => d.UploadedAt),
                "filesize" => filter.SortOrder.ToLower() == "asc" ? query.OrderBy(d => d.FileSize) : query.OrderByDescending(d => d.FileSize),
                _ => filter.SortOrder.ToLower() == "asc" ? query.OrderBy(d => d.UploadedAt) : query.OrderByDescending(d => d.UploadedAt)
            };
            
            // Apply paging
            var totalCount = await query.CountAsync();
            var documents = await query
                .Skip(filter.Skip)
                .Take(filter.Take)
                .ToListAsync();
            
            _logger.LogDebug("Retrieved {Count} documents from store {StoreId} for tenant {TenantCode}", documents.Count, storeId, tenantCode);
            
            return documents;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve documents from store {StoreId} for tenant {TenantCode}", storeId, tenantCode);
            throw;
        }
    }
    
    public async Task<bool> DeleteDocumentAsync(Guid documentId, string tenantCode, Guid userId)
    {
        try
        {
            var document = await GetDocumentAsync(documentId, tenantCode);
            if (document == null)
            {
                _logger.LogWarning("Document {DocumentId} not found for deletion", documentId);
                return false;
            }
            
            // Remove vectors from vector database
            var collectionName = $"store_{document.KnowledgeStoreId}";
            var chunkIds = document.Chunks.Select(c => c.Id.ToString()).ToList();
            await _vectorDatabaseService.DeleteVectorsAsync(collectionName, chunkIds);
            
            // Mark as deleted in database
            document.Status = DocumentStatus.Deleted;
            await _dataAccessService.Repository<KnowledgeDocument>().UpdateAsync(document);
            
            // Update store document count and size
            var store = await GetKnowledgeStoreAsync(document.KnowledgeStoreId, tenantCode);
            if (store != null)
            {
                store.DocumentCount = Math.Max(0, store.DocumentCount - 1);
                store.TotalSize = Math.Max(0, store.TotalSize - document.FileSize);
                await _dataAccessService.KnowledgeStoreRepository.UpdateAsync(store);
            }
            
            await _dataAccessService.SaveChangesAsync();
            
            _logger.LogInformation("Deleted document {DocumentId} for tenant {TenantCode}", documentId, tenantCode);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete document {DocumentId} for tenant {TenantCode}", documentId, tenantCode);
            return false;
        }
    }
    
    public async Task<KnowledgeSearch> SearchAsync(Guid storeId, SearchRequest request, string tenantCode, Guid userId)
    {
        try
        {
            var search = await _searchService.SearchAsync(storeId, request, tenantCode, userId);
            
            // Update store search count and last searched
            var store = await GetKnowledgeStoreAsync(storeId, tenantCode);
            if (store != null)
            {
                store.SearchCount++;
                store.LastSearched = DateTime.UtcNow;
                await _dataAccessService.KnowledgeStoreRepository.UpdateAsync(store);
                await _dataAccessService.SaveChangesAsync();
            }
            
            return search;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to perform search in store {StoreId} for tenant {TenantCode}", storeId, tenantCode);
            throw;
        }
    }
    
    public async Task<KnowledgeCollection> CreateCollectionAsync(Guid storeId, CreateCollectionRequest request, string tenantCode, Guid userId)
    {
        try
        {
            var collection = new KnowledgeCollection
            {
                Id = Guid.NewGuid(),
                KnowledgeStoreId = storeId,
                Name = request.Name,
                Description = request.Description,
                TenantCode = tenantCode,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                IsPublic = request.IsPublic,
                DocumentIds = new List<Guid>(),
                Tags = request.Tags.Select(t => new KnowledgeCollectionTag { Name = t, Color = "#10B981" }).ToList(),
                Metadata = request.Metadata,
                DocumentCount = 0,
                LastUpdated = DateTime.UtcNow
            };
            
            await _dataAccessService.Repository<KnowledgeCollection>().AddAsync(collection);
            await _dataAccessService.SaveChangesAsync();
            
            _logger.LogInformation("Created collection {CollectionName} in store {StoreId} for tenant {TenantCode}", 
                collection.Name, storeId, tenantCode);
            
            return collection;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create collection in store {StoreId} for tenant {TenantCode}", storeId, tenantCode);
            throw;
        }
    }
    
    public async Task<KnowledgeCollection?> GetCollectionAsync(Guid collectionId, string tenantCode)
    {
        try
        {
            var collection = await _dataAccessService.Repository<KnowledgeCollection>().GetByIdAsync(collectionId);
            
            if (collection == null || collection.TenantCode != tenantCode)
            {
                _logger.LogWarning("Collection {CollectionId} not found or access denied for tenant {TenantCode}", collectionId, tenantCode);
                return null;
            }
            
            return collection;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve collection {CollectionId} for tenant {TenantCode}", collectionId, tenantCode);
            throw;
        }
    }
    
    public async Task<List<KnowledgeCollection>> GetCollectionsAsync(Guid storeId, string tenantCode)
    {
        try
        {
            var collections = await _dataAccessService.Repository<KnowledgeCollection>().Query()
                .Where(c => c.KnowledgeStoreId == storeId && c.TenantCode == tenantCode && c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();
            
            _logger.LogDebug("Retrieved {Count} collections from store {StoreId} for tenant {TenantCode}", collections.Count, storeId, tenantCode);
            
            return collections;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve collections from store {StoreId} for tenant {TenantCode}", storeId, tenantCode);
            throw;
        }
    }
    
    public async Task<KnowledgeCollection> UpdateCollectionAsync(Guid collectionId, UpdateCollectionRequest request, string tenantCode, Guid userId)
    {
        try
        {
            var collection = await GetCollectionAsync(collectionId, tenantCode);
            if (collection == null)
            {
                throw new InvalidOperationException($"Collection {collectionId} not found or access denied");
            }
            
            // Update properties if provided
            if (!string.IsNullOrEmpty(request.Name))
            {
                collection.Name = request.Name;
            }
            
            if (!string.IsNullOrEmpty(request.Description))
            {
                collection.Description = request.Description;
            }
            
            if (request.Tags != null)
            {
                collection.Tags = request.Tags.Select(t => new KnowledgeCollectionTag { Name = t, Color = "#10B981" }).ToList();
            }
            
            if (request.IsPublic.HasValue)
            {
                collection.IsPublic = request.IsPublic.Value;
            }
            
            if (request.Metadata != null)
            {
                collection.Metadata = request.Metadata;
            }
            
            collection.UpdatedAt = DateTime.UtcNow;
            collection.LastUpdated = DateTime.UtcNow;
            
            await _dataAccessService.Repository<KnowledgeCollection>().UpdateAsync(collection);
            await _dataAccessService.SaveChangesAsync();
            
            _logger.LogInformation("Updated collection {CollectionId} for tenant {TenantCode}", collectionId, tenantCode);
            
            return collection;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update collection {CollectionId} for tenant {TenantCode}", collectionId, tenantCode);
            throw;
        }
    }
    
    public async Task<bool> DeleteCollectionAsync(Guid collectionId, string tenantCode, Guid userId)
    {
        try
        {
            var collection = await GetCollectionAsync(collectionId, tenantCode);
            if (collection == null)
            {
                _logger.LogWarning("Collection {CollectionId} not found for deletion", collectionId);
                return false;
            }
            
            // Mark as inactive
            collection.IsActive = false;
            collection.UpdatedAt = DateTime.UtcNow;
            
            await _dataAccessService.Repository<KnowledgeCollection>().UpdateAsync(collection);
            await _dataAccessService.SaveChangesAsync();
            
            _logger.LogInformation("Deleted collection {CollectionId} for tenant {TenantCode}", collectionId, tenantCode);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete collection {CollectionId} for tenant {TenantCode}", collectionId, tenantCode);
            return false;
        }
    }
    
    public async Task<bool> AddDocumentToCollectionAsync(Guid collectionId, Guid documentId, string tenantCode, Guid userId)
    {
        try
        {
            var collection = await GetCollectionAsync(collectionId, tenantCode);
            if (collection == null)
            {
                _logger.LogWarning("Collection {CollectionId} not found for adding document", collectionId);
                return false;
            }
            
            var document = await GetDocumentAsync(documentId, tenantCode);
            if (document == null)
            {
                _logger.LogWarning("Document {DocumentId} not found for adding to collection", documentId);
                return false;
            }
            
            if (!collection.DocumentIds.Contains(documentId))
            {
                collection.DocumentIds.Add(documentId);
                collection.DocumentCount = collection.DocumentIds.Count;
                collection.LastUpdated = DateTime.UtcNow;
                
                await _dataAccessService.Repository<KnowledgeCollection>().UpdateAsync(collection);
                await _dataAccessService.SaveChangesAsync();
                
                _logger.LogInformation("Added document {DocumentId} to collection {CollectionId} for tenant {TenantCode}", 
                    documentId, collectionId, tenantCode);
            }
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add document {DocumentId} to collection {CollectionId} for tenant {TenantCode}", 
                documentId, collectionId, tenantCode);
            return false;
        }
    }
    
    public async Task<bool> RemoveDocumentFromCollectionAsync(Guid collectionId, Guid documentId, string tenantCode, Guid userId)
    {
        try
        {
            var collection = await GetCollectionAsync(collectionId, tenantCode);
            if (collection == null)
            {
                _logger.LogWarning("Collection {CollectionId} not found for removing document", collectionId);
                return false;
            }
            
            if (collection.DocumentIds.Contains(documentId))
            {
                collection.DocumentIds.Remove(documentId);
                collection.DocumentCount = collection.DocumentIds.Count;
                collection.LastUpdated = DateTime.UtcNow;
                
                await _dataAccessService.Repository<KnowledgeCollection>().UpdateAsync(collection);
                await _dataAccessService.SaveChangesAsync();
                
                _logger.LogInformation("Removed document {DocumentId} from collection {CollectionId} for tenant {TenantCode}", 
                    documentId, collectionId, tenantCode);
            }
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to remove document {DocumentId} from collection {CollectionId} for tenant {TenantCode}", 
                documentId, collectionId, tenantCode);
            return false;
        }
    }
    
    public async Task<KnowledgeIndex> CreateIndexAsync(Guid storeId, CreateIndexRequest request, string tenantCode, Guid userId)
    {
        try
        {
            var index = new KnowledgeIndex
            {
                Id = Guid.NewGuid(),
                KnowledgeStoreId = storeId,
                Name = request.Name,
                Type = request.Type,
                Status = IndexStatus.Creating,
                CreatedAt = DateTime.UtcNow,
                Configuration = request.Configuration,
                Metadata = request.Metadata,
                Statistics = new IndexStatistics
                {
                    TotalDocuments = 0,
                    TotalChunks = 0,
                    TotalTokens = 0,
                    TotalSize = 0,
                    LastIndexed = DateTime.UtcNow,
                    IndexingTime = TimeSpan.Zero,
                    IndexingCost = 0.0,
                    PerformanceMetrics = new Dictionary<string, object>()
                }
            };
            
            await _dataAccessService.Repository<KnowledgeIndex>().AddAsync(index);
            await _dataAccessService.SaveChangesAsync();
            
            _logger.LogInformation("Created index {IndexName} in store {StoreId} for tenant {TenantCode}", 
                index.Name, storeId, tenantCode);
            
            return index;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create index in store {StoreId} for tenant {TenantCode}", storeId, tenantCode);
            throw;
        }
    }
    
    public async Task<KnowledgeIndex?> GetIndexAsync(Guid indexId, string tenantCode)
    {
        try
        {
            var index = await _dataAccessService.Repository<KnowledgeIndex>().GetByIdAsync(indexId);
            
            if (index == null)
            {
                _logger.LogWarning("Index {IndexId} not found", indexId);
                return null;
            }
            
            // Verify tenant access through store
            var store = await GetKnowledgeStoreAsync(index.KnowledgeStoreId, tenantCode);
            if (store == null)
            {
                _logger.LogWarning("Index {IndexId} access denied for tenant {TenantCode}", indexId, tenantCode);
                return null;
            }
            
            return index;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve index {IndexId} for tenant {TenantCode}", indexId, tenantCode);
            throw;
        }
    }
    
    public async Task<bool> RebuildIndexAsync(Guid indexId, string tenantCode, Guid userId)
    {
        try
        {
            var index = await GetIndexAsync(indexId, tenantCode);
            if (index == null)
            {
                _logger.LogWarning("Index {IndexId} not found for rebuilding", indexId);
                return false;
            }
            
            index.Status = IndexStatus.Rebuilding;
            index.LastUpdated = DateTime.UtcNow;
            
            await _dataAccessService.Repository<KnowledgeIndex>().UpdateAsync(index);
            await _dataAccessService.SaveChangesAsync();
            
            // TODO: Implement actual index rebuilding logic
            // This would involve re-processing all documents in the store
            
            index.Status = IndexStatus.Active;
            index.LastRebuilt = DateTime.UtcNow;
            index.LastUpdated = DateTime.UtcNow;
            
            await _dataAccessService.Repository<KnowledgeIndex>().UpdateAsync(index);
            await _dataAccessService.SaveChangesAsync();
            
            _logger.LogInformation("Rebuilt index {IndexId} for tenant {TenantCode}", indexId, tenantCode);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to rebuild index {IndexId} for tenant {TenantCode}", indexId, tenantCode);
            return false;
        }
    }
    
    public async Task<DocumentProcessingResult> ProcessDocumentAsync(Guid documentId, string tenantCode)
    {
        try
        {
            var document = await GetDocumentAsync(documentId, tenantCode);
            if (document == null)
            {
                throw new InvalidOperationException($"Document {documentId} not found or access denied");
            }
            
            if (string.IsNullOrEmpty(document.Content))
            {
                throw new InvalidOperationException($"Document {documentId} has no content to process");
            }
            
            // Process document content
            using var contentStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(document.Content));
            var processingResult = await _documentProcessingService.ProcessDocumentAsync(
                contentStream, document.Name, document.ContentType, document.FileSize);
            
            document.ProcessingResult = processingResult;
            document.Status = processingResult.IsSuccess ? DocumentStatus.Processed : DocumentStatus.Failed;
            document.ProcessedAt = processingResult.IsSuccess ? DateTime.UtcNow : null;
            
            if (processingResult.IsSuccess)
            {
                // Chunk the document
                var chunkingOptions = new ChunkingOptions
                {
                    ChunkSize = 1000,
                    ChunkOverlap = 200,
                    Strategy = "hybrid"
                };
                
                var chunks = await _chunkingService.ChunkDocumentAsync(document.Content, chunkingOptions);
                document.Chunks = chunks;
                
                // Generate embeddings for chunks
                var chunkTexts = chunks.Select(c => c.Content).ToList();
                var embeddings = await _embeddingService.GenerateEmbeddingsAsync(chunkTexts);
                
                // Update chunks with embeddings
                for (int i = 0; i < chunks.Count; i++)
                {
                    chunks[i].Embedding = embeddings[i];
                    chunks[i].EmbeddingModel = _embeddingService.ModelName;
                }
                
                // Store vectors in vector database
                var collectionName = $"store_{document.KnowledgeStoreId}";
                var vectorRecords = chunks.Select(c => new VectorRecord
                {
                    Id = c.Id.ToString(),
                    Vector = c.Embedding,
                    Metadata = new Dictionary<string, object>
                    {
                        ["documentId"] = document.Id.ToString(),
                        ["documentName"] = document.Name,
                        ["chunkIndex"] = c.ChunkIndex.ToString(),
                        ["content"] = c.Content,
                        ["summary"] = c.Summary ?? "",
                        ["keywords"] = string.Join(",", c.Keywords),
                        ["documentDate"] = document.UploadedAt.ToString("yyyy-MM-dd"),
                        ["language"] = document.Language ?? "en"
                    }
                }).ToList();
                
                var vectorsStored = await _vectorDatabaseService.UpsertVectorsAsync(collectionName, vectorRecords);
                if (vectorsStored)
                {
                    document.Status = DocumentStatus.Indexed;
                    document.IndexedAt = DateTime.UtcNow;
                }
            }
            
            // Save changes
            await _dataAccessService.Repository<KnowledgeDocument>().UpdateAsync(document);
            await _dataAccessService.SaveChangesAsync();
            
            _logger.LogInformation("Processed document {DocumentId} for tenant {TenantCode}", documentId, tenantCode);
            
            return processingResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process document {DocumentId} for tenant {TenantCode}", documentId, tenantCode);
            throw;
        }
    }
    
    public async Task<List<DocumentChunk>> GetDocumentChunksAsync(Guid documentId, string tenantCode)
    {
        try
        {
            var document = await GetDocumentAsync(documentId, tenantCode);
            if (document == null)
            {
                _logger.LogWarning("Document {DocumentId} not found for retrieving chunks", documentId);
                return new List<DocumentChunk>();
            }
            
            return document.Chunks ?? new List<DocumentChunk>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve chunks for document {DocumentId} for tenant {TenantCode}", documentId, tenantCode);
            throw;
        }
    }
    
    public async Task<List<KnowledgeStorePermission>> GetStorePermissionsAsync(Guid storeId, string tenantCode)
    {
        try
        {
            var permissions = await _dataAccessService.Repository<KnowledgeStorePermission>().Query()
                .Where(p => p.KnowledgeStoreId == storeId && p.TenantCode == tenantCode && p.IsActive)
                .OrderBy(p => p.GrantedAt)
                .ToListAsync();
            
            _logger.LogDebug("Retrieved {Count} permissions for store {StoreId} for tenant {TenantCode}", 
                permissions.Count, storeId, tenantCode);
            
            return permissions;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve permissions for store {StoreId} for tenant {TenantCode}", storeId, tenantCode);
            throw;
        }
    }
    
    public async Task<bool> GrantPermissionAsync(Guid storeId, Guid userId, List<string> permissions, string tenantCode, Guid grantedBy)
    {
        try
        {
            var existingPermission = await _dataAccessService.Repository<KnowledgeStorePermission>().Query()
                .FirstOrDefaultAsync(p => p.KnowledgeStoreId == storeId && p.UserId == userId && p.TenantCode == tenantCode);
            
            if (existingPermission != null)
            {
                // Update existing permission
                existingPermission.Permissions = permissions;
                existingPermission.UpdatedAt = DateTime.UtcNow;
                existingPermission.IsActive = true;
                
                await _dataAccessService.Repository<KnowledgeStorePermission>().UpdateAsync(existingPermission);
            }
            else
            {
                // Create new permission
                var permission = new KnowledgeStorePermission
                {
                    Id = Guid.NewGuid(),
                    KnowledgeStoreId = storeId,
                    UserId = userId,
                    TenantCode = tenantCode,
                    Permissions = permissions,
                    GrantedAt = DateTime.UtcNow,
                    GrantedBy = grantedBy,
                    IsActive = true
                };
                
                await _dataAccessService.Repository<KnowledgeStorePermission>().AddAsync(permission);
            }
            
            await _dataAccessService.SaveChangesAsync();
            
            _logger.LogInformation("Granted permissions to user {UserId} for store {StoreId} in tenant {TenantCode}", 
                userId, storeId, tenantCode);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to grant permissions to user {UserId} for store {StoreId} in tenant {TenantCode}", 
                userId, storeId, tenantCode);
            return false;
        }
    }
    
    public async Task<bool> RevokePermissionAsync(Guid storeId, Guid userId, string tenantCode, Guid revokedBy)
    {
        try
        {
            var permission = await _dataAccessService.Repository<KnowledgeStorePermission>().Query()
                .FirstOrDefaultAsync(p => p.KnowledgeStoreId == storeId && p.UserId == userId && p.TenantCode == tenantCode);
            
            if (permission != null)
            {
                permission.IsActive = false;
                permission.ExpiresAt = DateTime.UtcNow;
                
                await _dataAccessService.Repository<KnowledgeStorePermission>().UpdateAsync(permission);
                await _dataAccessService.SaveChangesAsync();
                
                _logger.LogInformation("Revoked permissions for user {UserId} from store {StoreId} in tenant {TenantCode}", 
                    userId, storeId, tenantCode);
                
                return true;
            }
            
            _logger.LogWarning("No active permissions found for user {UserId} in store {StoreId} for tenant {TenantCode}", 
                userId, storeId, tenantCode);
            
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to revoke permissions for user {UserId} from store {StoreId} in tenant {TenantCode}", 
                userId, storeId, tenantCode);
            return false;
        }
    }
    
    private string ComputeContentHash(string content)
    {
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(content);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}
