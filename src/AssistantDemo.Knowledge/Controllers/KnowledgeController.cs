using Microsoft.AspNetCore.Mvc;
using AssistantDemo.Knowledge.Interfaces;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Knowledge.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KnowledgeController : ControllerBase
{
    private readonly IKnowledgeService _knowledgeService;
    private readonly ILogger<KnowledgeController> _logger;
    
    public KnowledgeController(
        IKnowledgeService knowledgeService,
        ILogger<KnowledgeController> logger)
    {
        _knowledgeService = knowledgeService;
        _logger = logger;
    }
    
    [HttpPost("stores")]
    public async Task<ActionResult<KnowledgeStore>> CreateStore([FromBody] CreateKnowledgeStoreRequest request)
    {
        try
        {
            // In a real application, you'd get these from JWT token or user context
            var tenantCode = "demo"; // Placeholder
            var userId = Guid.NewGuid(); // Placeholder
            
            var store = await _knowledgeService.CreateKnowledgeStoreAsync(request, tenantCode, userId);
            return CreatedAtAction(nameof(GetStore), new { id = store.Id }, store);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create knowledge store");
            return BadRequest(new { error = ex.Message });
        }
    }
    
    [HttpGet("stores/{id}")]
    public async Task<ActionResult<KnowledgeStore>> GetStore(Guid id)
    {
        try
        {
            var tenantCode = "demo"; // Placeholder
            var store = await _knowledgeService.GetKnowledgeStoreAsync(id, tenantCode);
            
            if (store == null)
                return NotFound();
                
            return Ok(store);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get knowledge store {StoreId}", id);
            return BadRequest(new { error = ex.Message });
        }
    }
    
    [HttpPost("stores/{storeId}/documents")]
    public async Task<ActionResult<KnowledgeDocument>> UploadDocument(
        Guid storeId, 
        [FromBody] UploadDocumentRequest request)
    {
        try
        {
            var tenantCode = "demo"; // Placeholder
            var userId = Guid.NewGuid(); // Placeholder
            
            var document = await _knowledgeService.UploadDocumentAsync(storeId, request, tenantCode, userId);
            return CreatedAtAction(nameof(GetDocument), new { storeId, documentId = document.Id }, document);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to upload document to store {StoreId}", storeId);
            return BadRequest(new { error = ex.Message });
        }
    }
    
    [HttpGet("stores/{storeId}/documents/{documentId}")]
    public async Task<ActionResult<KnowledgeDocument>> GetDocument(Guid storeId, Guid documentId)
    {
        try
        {
            var tenantCode = "demo"; // Placeholder
            var document = await _knowledgeService.GetDocumentAsync(documentId, tenantCode);
            
            if (document == null)
                return NotFound();
                
            return Ok(document);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get document {DocumentId} from store {StoreId}", documentId, storeId);
            return BadRequest(new { error = ex.Message });
        }
    }
    
    [HttpPost("stores/{storeId}/search")]
    public async Task<ActionResult<KnowledgeSearch>> Search(
        Guid storeId, 
        [FromBody] SearchRequest request)
    {
        try
        {
            var tenantCode = "demo"; // Placeholder
            var userId = Guid.NewGuid(); // Placeholder
            
            var search = await _knowledgeService.SearchAsync(storeId, request, tenantCode, userId);
            return Ok(search);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Search failed for store {StoreId}", storeId);
            return BadRequest(new { error = ex.Message });
        }
    }
    
    [HttpGet("health")]
    public async Task<ActionResult<object>> Health()
    {
        try
        {
            var health = new
            {
                status = "healthy",
                timestamp = DateTime.UtcNow,
                services = new
                {
                    knowledgeService = "available",
                    documentProcessing = "available",
                    chunking = "available",
                    embedding = "available",
                    vectorDatabase = "available",
                    search = "available"
                }
            };
            
            return Ok(health);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check failed");
            return StatusCode(500, new { status = "unhealthy", error = ex.Message });
        }
    }
}

