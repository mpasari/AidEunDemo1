namespace AssistantDemo.Application.DTOs;

/// <summary>
/// Predefined user personas for different industries
/// </summary>
public static class UserPersonas
{
    public static readonly List<PersonaResponse> DefaultPersonas = new()
    {
        // Healthcare Industry
        new PersonaResponse
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Dr. Sarah Chen",
            Description = "Emergency Medicine Physician with 15 years of experience",
            Industry = "Healthcare",
            Role = "Emergency Medicine Physician",
            Background = "Dr. Chen works in a busy urban emergency department, handling critical cases and managing complex patient care. She needs quick access to medical information, drug interactions, and treatment protocols.",
            Goals = "Improve patient outcomes, reduce diagnostic time, stay updated with latest medical research",
            Challenges = "Time constraints, complex cases, need for rapid decision-making, staying current with medical advances",
            PreferredTools = new List<string> { "medical_database", "drug_interaction_checker", "clinical_guidelines", "medical_literature_search" },
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UsageCount = 0
        },
        
        new PersonaResponse
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Name = "Dr. Marcus Rodriguez",
            Description = "Research Scientist in Pharmaceutical Development",
            Industry = "Healthcare",
            Role = "Pharmaceutical Researcher",
            Background = "Dr. Rodriguez leads drug discovery projects, analyzing clinical trial data and developing new therapeutic compounds. He needs tools for data analysis, literature review, and regulatory compliance.",
            Goals = "Accelerate drug development, improve clinical trial design, ensure regulatory compliance",
            Challenges = "Complex data analysis, regulatory requirements, literature review, collaboration across teams",
            PreferredTools = new List<string> { "data_analyzer", "clinical_trial_database", "regulatory_compliance", "scientific_literature" },
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UsageCount = 0
        },
        
        // Finance Industry
        new PersonaResponse
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Name = "Jennifer Park",
            Description = "Investment Portfolio Manager at a major hedge fund",
            Industry = "Finance",
            Role = "Portfolio Manager",
            Background = "Jennifer manages a $2 billion portfolio, making investment decisions based on market analysis, economic indicators, and company research. She needs real-time market data and analytical tools.",
            Goals = "Maximize portfolio returns, manage risk, identify investment opportunities",
            Challenges = "Market volatility, risk management, time-sensitive decisions, complex financial models",
            PreferredTools = new List<string> { "market_data", "financial_analysis", "risk_calculator", "economic_indicators" },
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UsageCount = 0
        },
        
        new PersonaResponse
        {
            Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
            Name = "David Thompson",
            Description = "Compliance Officer at a multinational bank",
            Industry = "Finance",
            Role = "Compliance Officer",
            Background = "David ensures the bank adheres to international regulations, monitors transactions for suspicious activity, and maintains compliance documentation. He needs regulatory research and reporting tools.",
            Goals = "Ensure regulatory compliance, prevent financial crimes, maintain audit trails",
            Challenges = "Complex regulations, international compliance, suspicious activity detection, documentation management",
            PreferredTools = new List<string> { "regulatory_database", "compliance_checker", "document_generator", "audit_trail" },
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UsageCount = 0
        },
        
        // Technology Industry
        new PersonaResponse
        {
            Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
            Name = "Alex Kim",
            Description = "Senior Software Engineer at a tech startup",
            Industry = "Technology",
            Role = "Software Engineer",
            Background = "Alex develops full-stack applications, manages cloud infrastructure, and collaborates with cross-functional teams. He needs coding assistance, API documentation, and deployment tools.",
            Goals = "Ship quality code quickly, improve system performance, mentor junior developers",
            Challenges = "Complex technical problems, tight deadlines, legacy code maintenance, system scaling",
            PreferredTools = new List<string> { "code_assistant", "api_documentation", "performance_monitor", "deployment_tools" },
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UsageCount = 0
        },
        
        new PersonaResponse
        {
            Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
            Name = "Priya Sharma",
            Description = "Product Manager for AI/ML products",
            Industry = "Technology",
            Role = "Product Manager",
            Background = "Priya leads product development for AI-powered applications, working with engineering teams, customers, and stakeholders. She needs market research, user feedback analysis, and project management tools.",
            Goals = "Launch successful products, understand user needs, drive product strategy",
            Challenges = "Balancing technical and business requirements, managing stakeholder expectations, competitive analysis",
            PreferredTools = new List<string> { "market_research", "user_analytics", "project_management", "competitive_analysis" },
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UsageCount = 0
        },
        
        // Legal Industry
        new PersonaResponse
        {
            Id = Guid.Parse("77777777-7777-7777-7777-777777777777"),
            Name = "Attorney Robert Williams",
            Description = "Corporate Lawyer specializing in mergers and acquisitions",
            Industry = "Legal",
            Role = "Corporate Attorney",
            Background = "Robert handles complex M&A transactions, contract negotiations, and corporate governance matters. He needs legal research, document analysis, and regulatory compliance tools.",
            Goals = "Close deals efficiently, protect client interests, ensure regulatory compliance",
            Challenges = "Complex legal structures, regulatory requirements, tight deadlines, document review",
            PreferredTools = new List<string> { "legal_database", "contract_analyzer", "regulatory_compliance", "document_review" },
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UsageCount = 0
        },
        
        // Education Industry
        new PersonaResponse
        {
            Id = Guid.Parse("88888888-8888-8888-8888-888888888888"),
            Name = "Professor Maria Gonzalez",
            Description = "University Professor in Environmental Science",
            Industry = "Education",
            Role = "Research Professor",
            Background = "Maria conducts environmental research, teaches graduate students, and publishes scientific papers. She needs research tools, data analysis, and academic writing assistance.",
            Goals = "Publish high-impact research, secure funding, mentor students",
            Challenges = "Research funding, data analysis complexity, publication pressure, teaching responsibilities",
            PreferredTools = new List<string> { "research_database", "data_analyzer", "academic_writing", "grant_finder" },
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UsageCount = 0
        },
        
        // Manufacturing Industry
        new PersonaResponse
        {
            Id = Guid.Parse("99999999-9999-9999-9999-999999999999"),
            Name = "Michael O'Connor",
            Description = "Operations Manager at an automotive manufacturing plant",
            Industry = "Manufacturing",
            Role = "Operations Manager",
            Background = "Michael oversees production operations, manages supply chains, and ensures quality control. He needs production monitoring, supply chain management, and quality assurance tools.",
            Goals = "Increase production efficiency, reduce costs, maintain quality standards",
            Challenges = "Supply chain disruptions, quality control, production scheduling, cost management",
            PreferredTools = new List<string> { "production_monitor", "supply_chain_tracker", "quality_control", "cost_analyzer" },
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UsageCount = 0
        },
        
        // Marketing Industry
        new PersonaResponse
        {
            Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            Name = "Lisa Chen",
            Description = "Digital Marketing Director at a consumer goods company",
            Industry = "Marketing",
            Role = "Marketing Director",
            Background = "Lisa leads digital marketing campaigns, analyzes customer data, and manages brand strategy. She needs marketing analytics, customer insights, and campaign management tools.",
            Goals: "Increase brand awareness, improve customer engagement, optimize marketing ROI",
            Challenges = "Data analysis complexity, campaign optimization, customer behavior understanding, ROI measurement",
            PreferredTools = new List<string> { "marketing_analytics", "customer_insights", "campaign_manager", "social_media_monitor" },
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UsageCount = 0
        }
    };
    
    /// <summary>
    /// Get persona by industry
    /// </summary>
    public static List<PersonaResponse> GetPersonasByIndustry(string industry)
    {
        return DefaultPersonas
            .Where(p => p.Industry.Equals(industry, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
    
    /// <summary>
    /// Get persona by role
    /// </summary>
    public static List<PersonaResponse> GetPersonasByRole(string role)
    {
        return DefaultPersonas
            .Where(p => p.Role.Equals(role, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
    
    /// <summary>
    /// Get random persona for testing
    /// </summary>
    public static PersonaResponse GetRandomPersona()
    {
        var random = new Random();
        return DefaultPersonas[random.Next(DefaultPersonas.Count)];
    }
    
    /// <summary>
    /// Get persona by ID
    /// </summary>
    public static PersonaResponse? GetPersonaById(Guid id)
    {
        return DefaultPersonas.FirstOrDefault(p => p.Id == id);
    }
}
