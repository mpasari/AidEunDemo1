using Microsoft.Extensions.Logging;
using Moq;
using AssistantDemo.Knowledge.Services.DocumentProcessors;
using AssistantDemo.Knowledge.Interfaces;
using Xunit;

namespace AssistantDemo.UnitTests.Knowledge;

public class TextDocumentProcessorTests
{
    private readonly Mock<ILogger<TextDocumentProcessor>> _mockLogger;
    private readonly TextDocumentProcessor _processor;
    
    public TextDocumentProcessorTests()
    {
        _mockLogger = new Mock<ILogger<TextDocumentProcessor>>();
        _processor = new TextDocumentProcessor(_mockLogger.Object);
    }
    
    [Fact]
    public void SupportedFileType_ShouldReturnTextPlain()
    {
        // Assert
        Assert.Equal("text/plain", _processor.SupportedFileType);
    }
    
    [Fact]
    public void SupportedExtension_ShouldReturnTxt()
    {
        // Assert
        Assert.Equal(".txt", _processor.SupportedExtension);
    }
    
    [Fact]
    public void MaxFileSize_ShouldReturn10MB()
    {
        // Assert
        Assert.Equal(10 * 1024 * 1024, _processor.MaxFileSize);
    }
    
    [Fact]
    public async Task CanProcess_WithValidTextFile_ShouldReturnTrue()
    {
        // Arrange
        var fileName = "test.txt";
        var contentType = "text/plain";
        var fileSize = 1024;
        
        // Act
        var result = _processor.CanProcess(fileName, contentType, fileSize);
        
        // Assert
        Assert.True(result);
    }
    
    [Fact]
    public async Task CanProcess_WithLargeFile_ShouldReturnFalse()
    {
        // Arrange
        var fileName = "large.txt";
        var contentType = "text/plain";
        var fileSize = 11 * 1024 * 1024; // 11MB
        
        // Act
        var result = _processor.CanProcess(fileName, contentType, fileSize);
        
        // Assert
        Assert.False(result);
    }
    
    [Fact]
    public async Task CanProcess_WithMarkdownFile_ShouldReturnTrue()
    {
        // Arrange
        var fileName = "document.md";
        var contentType = "text/markdown";
        var fileSize = 1024;
        
        // Act
        var result = _processor.CanProcess(fileName, contentType, fileSize);
        
        // Assert
        Assert.True(result);
    }
    
    [Fact]
    public async Task CanProcess_WithLogFile_ShouldReturnTrue()
    {
        // Arrange
        var fileName = "app.log";
        var contentType = "text/plain";
        var fileSize = 1024;
        
        // Act
        var result = _processor.CanProcess(fileName, contentType, fileSize);
        
        // Assert
        Assert.True(result);
    }
    
    [Fact]
    public async Task ExtractTextAsync_WithValidContent_ShouldReturnContent()
    {
        // Arrange
        var content = "This is a test document content.";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));
        
        // Act
        var result = await _processor.ExtractTextAsync(stream);
        
        // Assert
        Assert.Equal(content, result);
    }
    
    [Fact]
    public async Task ExtractTextAsync_WithEmptyStream_ShouldReturnEmptyString()
    {
        // Arrange
        using var stream = new MemoryStream();
        
        // Act
        var result = await _processor.ExtractTextAsync(stream);
        
        // Assert
        Assert.Equal(string.Empty, result);
    }
    
    [Fact]
    public async Task ExtractMetadataAsync_WithValidContent_ShouldReturnMetadata()
    {
        // Arrange
        var content = "This is a test document with some content.";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));
        
        // Act
        var metadata = await _processor.ExtractMetadataAsync(stream);
        
        // Assert
        Assert.NotNull(metadata);
        Assert.True(metadata.Count > 0);
        Assert.Contains(metadata, m => m.StartsWith("ContentType:text/plain"));
        Assert.Contains(metadata, m => m.StartsWith("CharacterCount:"));
        Assert.Contains(metadata, m => m.StartsWith("WordCount:"));
        Assert.Contains(metadata, m => m.StartsWith("LineCount:"));
    }
    
    [Fact]
    public async Task ExtractMetadataAsync_WithStructuredContent_ShouldDetectDocumentType()
    {
        // Arrange
        var content = "Chapter 1\n\nThis is the first chapter of our document.\n\nSection 1.1\n\nHere we discuss the first section.";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));
        
        // Act
        var metadata = await _processor.ExtractMetadataAsync(stream);
        
        // Assert
        Assert.Contains(metadata, m => m.StartsWith("DocumentType:Structured"));
    }
    
    [Fact]
    public async Task ExtractMetadataAsync_WithLetterContent_ShouldDetectDocumentType()
    {
        // Arrange
        var content = "Dear Sir,\n\nI hope this letter finds you well.\n\nSincerely,\nJohn Doe";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));
        
        // Act
        var metadata = await _processor.ExtractMetadataAsync(stream);
        
        // Assert
        Assert.Contains(metadata, m => m.StartsWith("DocumentType:Letter"));
    }
    
    [Fact]
    public async Task ProcessAsync_WithValidDocument_ShouldReturnSuccessResult()
    {
        // Arrange
        var content = "This is a test document for processing.";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));
        var fileName = "test.txt";
        var contentType = "text/plain";
        
        // Act
        var result = await _processor.ProcessAsync(stream, fileName, contentType);
        
        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.ChunkCount);
        Assert.True(result.ProcessingTime > TimeSpan.Zero);
        Assert.Empty(result.Errors);
        Assert.NotNull(result.ProcessingMetrics);
        Assert.True(result.ProcessingMetrics.ContainsKey("fileSize"));
        Assert.True(result.ProcessingMetrics.ContainsKey("characterCount"));
        Assert.True(result.ProcessingMetrics.ContainsKey("wordCount"));
    }
    
    [Fact]
    public async Task ProcessAsync_WithEmptyDocument_ShouldReturnSuccessResult()
    {
        // Arrange
        var content = "";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));
        var fileName = "empty.txt";
        var contentType = "text/plain";
        
        // Act
        var result = await _processor.ProcessAsync(stream, fileName, contentType);
        
        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.ChunkCount);
        Assert.Equal(0, result.TotalTokens);
    }
    
    [Fact]
    public async Task ProcessAsync_WithException_ShouldReturnFailureResult()
    {
        // Arrange
        var stream = new Mock<Stream>();
        stream.Setup(s => s.Length).Throws(new InvalidOperationException("Test exception"));
        var fileName = "error.txt";
        var contentType = "text/plain";
        
        // Act
        var result = await _processor.ProcessAsync(stream.Object, fileName, contentType);
        
        // Assert
        Assert.NotNull(result);
        Assert.False(result.IsSuccess);
        Assert.Contains("Test exception", result.Errors);
        Assert.True(result.ProcessingTime > TimeSpan.Zero);
    }
}

