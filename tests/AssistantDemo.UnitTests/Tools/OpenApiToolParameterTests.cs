using AssistantDemo.Core.Tools;
using Xunit;

namespace AssistantDemo.UnitTests.Tools;

public class OpenApiToolParameterTests
{
    [Fact]
    public async Task IsValidAsync_StringParameter_ValidString_ReturnsTrue()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("name", "User name", "string", true, null);
        
        // Act
        var isValid = await parameter.IsValidAsync("John Doe");
        
        // Assert
        Assert.True(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_StringParameter_InvalidType_ReturnsFalse()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("name", "User name", "string", true, null);
        
        // Act
        var isValid = await parameter.IsValidAsync(123);
        
        // Assert
        Assert.False(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_IntegerParameter_ValidInteger_ReturnsTrue()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("age", "User age", "integer", true, null);
        
        // Act
        var isValid = await parameter.IsValidAsync(25);
        
        // Assert
        Assert.True(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_IntegerParameter_ValidLong_ReturnsTrue()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("age", "User age", "integer", true, null);
        
        // Act
        var isValid = await parameter.IsValidAsync(25L);
        
        // Assert
        Assert.True(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_IntegerParameter_InvalidType_ReturnsFalse()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("age", "User age", "integer", true, null);
        
        // Act
        var isValid = await parameter.IsValidAsync("25");
        
        // Assert
        Assert.False(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_NumberParameter_ValidFloat_ReturnsTrue()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("price", "Product price", "number", true, null);
        
        // Act
        var isValid = await parameter.IsValidAsync(19.99f);
        
        // Assert
        Assert.True(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_NumberParameter_ValidDecimal_ReturnsTrue()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("price", "Product price", "number", true, null);
        
        // Act
        var isValid = await parameter.IsValidAsync(19.99m);
        
        // Assert
        Assert.True(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_BooleanParameter_ValidBoolean_ReturnsTrue()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("active", "Is active", "boolean", true, null);
        
        // Act
        var isValid = await parameter.IsValidAsync(true);
        
        // Assert
        Assert.True(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_BooleanParameter_InvalidType_ReturnsFalse()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("active", "Is active", "boolean", true, null);
        
        // Act
        var isValid = await parameter.IsValidAsync("true");
        
        // Assert
        Assert.False(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_ArrayParameter_ValidArray_ReturnsTrue()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("tags", "Product tags", "array", true, null);
        
        // Act
        var isValid = await parameter.IsValidAsync(new[] { "electronics", "gadgets" });
        
        // Assert
        Assert.True(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_ArrayParameter_String_ReturnsFalse()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("tags", "Product tags", "array", true, null);
        
        // Act
        var isValid = await parameter.IsValidAsync("electronics,gadgets");
        
        // Assert
        Assert.False(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_ObjectParameter_ValidObject_ReturnsTrue()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("user", "User object", "object", true, null);
        
        // Act
        var isValid = await parameter.IsValidAsync(new { name = "John", age = 25 });
        
        // Assert
        Assert.True(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_RequiredParameter_NullValue_ReturnsFalse()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("name", "User name", "string", true, null);
        
        // Act
        var isValid = await parameter.IsValidAsync(null);
        
        // Assert
        Assert.False(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_OptionalParameter_NullValue_ReturnsTrue()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("name", "User name", "string", false, null);
        
        // Act
        var isValid = await parameter.IsValidAsync(null);
        
        // Assert
        Assert.True(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_StringParameter_WithMinLength_ValidLength_ReturnsTrue()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("name", "User name", "string", true, null)
        {
            MinLength = 3
        };
        
        // Act
        var isValid = await parameter.IsValidAsync("John");
        
        // Assert
        Assert.True(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_StringParameter_WithMinLength_TooShort_ReturnsFalse()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("name", "User name", "string", true, null)
        {
            MinLength = 3
        };
        
        // Act
        var isValid = await parameter.IsValidAsync("Jo");
        
        // Assert
        Assert.False(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_StringParameter_WithMaxLength_ValidLength_ReturnsTrue()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("name", "User name", "string", true, null)
        {
            MaxLength = 10
        };
        
        // Act
        var isValid = await parameter.IsValidAsync("John Doe");
        
        // Assert
        Assert.True(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_StringParameter_WithMaxLength_TooLong_ReturnsFalse()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("name", "User name", "string", true, null)
        {
            MaxLength = 10
        };
        
        // Act
        var isValid = await parameter.IsValidAsync("John Doe Smith");
        
        // Assert
        Assert.False(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_IntegerParameter_WithMinimum_ValidValue_ReturnsTrue()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("age", "User age", "integer", true, null)
        {
            Minimum = 18
        };
        
        // Act
        var isValid = await parameter.IsValidAsync(25);
        
        // Assert
        Assert.True(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_IntegerParameter_WithMinimum_TooSmall_ReturnsFalse()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("age", "User age", "integer", true, null)
        {
            Minimum = 18
        };
        
        // Act
        var isValid = await parameter.IsValidAsync(16);
        
        // Assert
        Assert.False(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_IntegerParameter_WithMaximum_ValidValue_ReturnsTrue()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("age", "User age", "integer", true, null)
        {
            Maximum = 65
        };
        
        // Act
        var isValid = await parameter.IsValidAsync(45);
        
        // Assert
        Assert.True(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_IntegerParameter_WithMaximum_TooLarge_ReturnsFalse()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("age", "User age", "integer", true, null)
        {
            Maximum = 65
        };
        
        // Act
        var isValid = await parameter.IsValidAsync(70);
        
        // Assert
        Assert.False(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_StringParameter_WithPattern_ValidPattern_ReturnsTrue()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("email", "Email address", "string", true, null)
        {
            Pattern = @"^[^@]+@[^@]+\.[^@]+$"
        };
        
        // Act
        var isValid = await parameter.IsValidAsync("john@example.com");
        
        // Assert
        Assert.True(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_StringParameter_WithPattern_InvalidPattern_ReturnsFalse()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("email", "Email address", "string", true, null)
        {
            Pattern = @"^[^@]+@[^@]+\.[^@]+$"
        };
        
        // Act
        var isValid = await parameter.IsValidAsync("invalid-email");
        
        // Assert
        Assert.False(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_StringParameter_WithAllowedValues_ValidValue_ReturnsTrue()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("status", "User status", "string", true, null)
        {
            AllowedValues = new[] { "active", "inactive", "pending" }
        };
        
        // Act
        var isValid = await parameter.IsValidAsync("active");
        
        // Assert
        Assert.True(isValid);
    }
    
    [Fact]
    public async Task IsValidAsync_StringParameter_WithAllowedValues_InvalidValue_ReturnsFalse()
    {
        // Arrange
        var parameter = new OpenApiToolParameter("status", "User status", "string", true, null)
        {
            AllowedValues = new[] { "active", "inactive", "pending" }
        };
        
        // Act
        var isValid = await parameter.IsValidAsync("unknown");
        
        // Assert
        Assert.False(isValid);
    }
}
