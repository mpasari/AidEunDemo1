using Microsoft.Extensions.Logging;
using Moq;
using AssistantDemo.Knowledge.Services;
using AssistantDemo.Knowledge.Interfaces;
using Xunit;

namespace AssistantDemo.UnitTests.Knowledge;

public class ChunkingServiceTests
{
    private readonly Mock<ILogger<ChunkingService>> _mockLogger;
    private readonly ChunkingService _chunkingService;
    
    public ChunkingServiceTests()
    {
        _mockLogger = new Mock<ILogger<ChunkingService>>();
        _chunkingService = new ChunkingService(_mockLogger.Object);
    }
    
    [Fact]
    public async Task ChunkTextAsync_WithFixedStrategy_ShouldCreateCorrectChunks()
    {
        // Arrange
        var text = "This is a test document. It has multiple sentences. Each sentence should be processed correctly.";
        var chunkSize = 20;
        var chunkOverlap = 5;
        
        // Act
        var chunks = await _chunkingService.ChunkTextAsync(text, chunkSize, chunkOverlap);
        
        // Assert
        Assert.NotNull(chunks);
        Assert.True(chunks.Count > 0);
        
        foreach (var chunk in chunks)
        {
            Assert.True(chunk.CharacterCount <= chunkSize);
            Assert.NotNull(chunk.Content);
            Assert.NotEmpty(chunk.Content);
        }
    }
    
    [Fact]
    public async Task ChunkTextAsync_WithSemanticStrategy_ShouldRespectSentenceBoundaries()
    {
        // Arrange
        var text = "First sentence. Second sentence. Third sentence.";
        var options = new ChunkingOptions
        {
            ChunkSize = 50,
            ChunkOverlap = 10,
            Strategy = "semantic"
        };
        
        // Act
        var chunks = await _chunkingService.ChunkTextAsync(text, options);
        
        // Assert
        Assert.NotNull(chunks);
        Assert.True(chunks.Count > 0);
        
        // Verify that chunks don't break in the middle of sentences
        foreach (var chunk in chunks)
        {
            var content = chunk.Content;
            if (content.Contains(".") && content != chunks.Last().Content)
            {
                Assert.EndsWith(".", content.Trim());
            }
        }
    }
    
    [Fact]
    public async Task ChunkTextAsync_WithHybridStrategy_ShouldCombineApproaches()
    {
        // Arrange
        var text = "This is a longer document that will require multiple chunks. It contains various sentences with different lengths. Some are short. Others are much longer and will need to be split further.";
        var options = new ChunkingOptions
        {
            ChunkSize = 30,
            ChunkOverlap = 5,
            Strategy = "hybrid"
        };
        
        // Act
        var chunks = await _chunkingService.ChunkTextAsync(text, options);
        
        // Assert
        Assert.NotNull(chunks);
        Assert.True(chunks.Count > 0);
        
        foreach (var chunk in chunks)
        {
            Assert.True(chunk.CharacterCount <= options.ChunkSize);
        }
    }
    
    [Fact]
    public async Task ValidateChunksAsync_WithValidChunks_ShouldReturnValidResult()
    {
        // Arrange
        var chunks = new List<DocumentChunk>
        {
            new DocumentChunk
            {
                Id = Guid.NewGuid(),
                Content = "First chunk content",
                CharacterCount = 20,
                TokenCount = 5
            },
            new DocumentChunk
            {
                Id = Guid.NewGuid(),
                Content = "Second chunk content",
                CharacterCount = 22,
                TokenCount = 6
            }
        };
        
        // Act
        var result = await _chunkingService.ValidateChunksAsync(chunks);
        
        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsValid);
        Assert.Equal(2, result.TotalChunks);
        Assert.Equal(42, result.TotalCharacters);
        Assert.Equal(11, result.TotalTokens);
        Assert.Empty(result.Errors);
    }
    
    [Fact]
    public async Task ValidateChunksAsync_WithEmptyChunks_ShouldReturnInvalidResult()
    {
        // Arrange
        var chunks = new List<DocumentChunk>();
        
        // Act
        var result = await _chunkingService.ValidateChunksAsync(chunks);
        
        // Assert
        Assert.NotNull(result);
        Assert.False(result.IsValid);
        Assert.Contains("No chunks generated", result.Errors);
    }
    
    [Fact]
    public async Task ValidateChunksAsync_WithOversizedChunks_ShouldReturnWarnings()
    {
        // Arrange
        var chunks = new List<DocumentChunk>
        {
            new DocumentChunk
            {
                Id = Guid.NewGuid(),
                Content = new string('a', 2500), // Oversized chunk
                CharacterCount = 2500,
                TokenCount = 625
            }
        };
        
        // Act
        var result = await _chunkingService.ValidateChunksAsync(chunks);
        
        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsValid);
        Assert.Contains("exceed recommended size", result.Warnings.First());
    }
    
    [Fact]
    public async Task OptimizeChunksAsync_ShouldCleanAndOptimizeChunks()
    {
        // Arrange
        var chunks = new List<DocumentChunk>
        {
            new DocumentChunk
            {
                Id = Guid.NewGuid(),
                Content = "  Content with extra spaces  ",
                CharacterCount = 28,
                TokenCount = 7
            }
        };
        
        var options = new ChunkingOptions
        {
            ChunkSize = 1000,
            ChunkOverlap = 200
        };
        
        // Act
        var optimizedChunks = await _chunkingService.OptimizeChunksAsync(chunks, options);
        
        // Assert
        Assert.NotNull(optimizedChunks);
        Assert.Single(optimizedChunks);
        
        var optimizedChunk = optimizedChunks.First();
        Assert.Equal("Content with extra spaces", optimizedChunk.Content);
        Assert.Equal(24, optimizedChunk.CharacterCount);
    }
}

