import React, { useState } from 'react';
import { 
  WrenchScrewdriverIcon, 
  PlayIcon, 
  StopIcon, 
  InformationCircleIcon,
  CheckCircleIcon,
  ExclamationTriangleIcon
} from '@heroicons/react/24/outline';

interface Tool {
  id: string;
  name: string;
  description: string;
  category: string;
  status: 'available' | 'running' | 'error';
  lastUsed?: Date;
  executionTime?: number;
}

const mockTools: Tool[] = [
  {
    id: '1',
    name: 'Web Search',
    description: 'Search the web for current information and news',
    category: 'Search',
    status: 'available',
    lastUsed: new Date(Date.now() - 1000 * 60 * 30), // 30 minutes ago
    executionTime: 2.3
  },
  {
    id: '2',
    name: 'Document Processor',
    description: 'Process and analyze documents (PDF, Word, Excel)',
    category: 'Document',
    status: 'available',
    lastUsed: new Date(Date.now() - 1000 * 60 * 60 * 2), // 2 hours ago
    executionTime: 5.7
  },
  {
    id: '3',
    name: 'Code Analyzer',
    description: 'Analyze and review code for best practices',
    category: 'Development',
    status: 'running',
    lastUsed: new Date(),
    executionTime: 1.2
  },
  {
    id: '4',
    name: 'Data Visualizer',
    description: 'Create charts and visualizations from data',
    category: 'Analytics',
    status: 'error',
    lastUsed: new Date(Date.now() - 1000 * 60 * 60 * 24), // 1 day ago
    executionTime: 3.1
  },
  {
    id: '5',
    name: 'Email Composer',
    description: 'Help compose professional emails',
    category: 'Communication',
    status: 'available',
    lastUsed: new Date(Date.now() - 1000 * 60 * 60 * 12), // 12 hours ago
    executionTime: 0.8
  }
];

export const ToolsPage: React.FC = () => {
  const [tools, setTools] = useState<Tool[]>(mockTools);
  const [selectedTool, setSelectedTool] = useState<Tool | null>(null);
  const [isExecuting, setIsExecuting] = useState(false);

  const handleExecuteTool = async (tool: Tool) => {
    if (tool.status === 'running') return;
    
    setSelectedTool(tool);
    setIsExecuting(true);
    
    // Update tool status
    setTools(prev => prev.map(t => 
      t.id === tool.id ? { ...t, status: 'running' as const } : t
    ));

    // Simulate tool execution
    setTimeout(() => {
      setTools(prev => prev.map(t => 
        t.id === tool.id ? { 
          ...t, 
          status: 'available' as const,
          lastUsed: new Date(),
          executionTime: Math.random() * 10 + 1
        } : t
      ));
      setIsExecuting(false);
    }, 2000 + Math.random() * 3000);
  };

  const handleStopTool = (tool: Tool) => {
    setTools(prev => prev.map(t => 
      t.id === tool.id ? { ...t, status: 'available' as const } : t
    ));
    setIsExecuting(false);
  };

  const getStatusIcon = (status: Tool['status']) => {
    switch (status) {
      case 'available':
        return <CheckCircleIcon className="h-5 w-5 text-green-500" />;
      case 'running':
        return <div className="h-5 w-5 bg-blue-500 rounded-full animate-pulse" />;
      case 'error':
        return <ExclamationTriangleIcon className="h-5 w-5 text-red-500" />;
      default:
        return <InformationCircleIcon className="h-5 w-5 text-gray-400" />;
    }
  };

  const getStatusText = (status: Tool['status']) => {
    switch (status) {
      case 'available':
        return 'Available';
      case 'running':
        return 'Running';
      case 'error':
        return 'Error';
      default:
        return 'Unknown';
    }
  };

  const getStatusColor = (status: Tool['status']) => {
    switch (status) {
      case 'available':
        return 'text-green-600 bg-green-100 dark:bg-green-900/20';
      case 'running':
        return 'text-blue-600 bg-blue-100 dark:bg-blue-900/20';
      case 'error':
        return 'text-red-600 bg-red-100 dark:bg-red-900/20';
      default:
        return 'text-gray-600 bg-gray-100 dark:bg-gray-900/20';
    }
  };

  return (
    <div className="space-y-6">
      {/* Header */}
      <div>
        <h1 className="text-2xl font-bold text-foreground">AI Tools</h1>
        <p className="text-muted-foreground">
          Test and manage the available AI tools and integrations
        </p>
      </div>

      {/* Tools Grid */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {tools.map((tool) => (
          <div key={tool.id} className="card hover:shadow-md transition-shadow">
            <div className="flex items-start justify-between mb-4">
              <div className="flex items-center space-x-2">
                <WrenchScrewdriverIcon className="h-6 w-6 text-ai-primary" />
                <h3 className="text-lg font-semibold text-foreground">{tool.name}</h3>
              </div>
              {getStatusIcon(tool.status)}
            </div>
            
            <p className="text-sm text-muted-foreground mb-4">{tool.description}</p>
            
            <div className="space-y-3">
              <div className="flex items-center justify-between text-sm">
                <span className="text-muted-foreground">Category:</span>
                <span className="font-medium text-foreground">{tool.category}</span>
              </div>
              
              <div className="flex items-center justify-between text-sm">
                <span className="text-muted-foreground">Status:</span>
                <span className={`px-2 py-1 rounded-full text-xs font-medium ${getStatusColor(tool.status)}`}>
                  {getStatusText(tool.status)}
                </span>
              </div>
              
              {tool.lastUsed && (
                <div className="flex items-center justify-between text-sm">
                  <span className="text-muted-foreground">Last used:</span>
                  <span className="text-foreground">
                    {tool.lastUsed.toLocaleTimeString()}
                  </span>
                </div>
              )}
              
              {tool.executionTime && (
                <div className="flex items-center justify-between text-sm">
                  <span className="text-muted-foreground">Avg. time:</span>
                  <span className="text-foreground">{tool.executionTime.toFixed(1)}s</span>
                </div>
              )}
            </div>
            
            <div className="mt-4 flex space-x-2">
              {tool.status === 'running' ? (
                <button
                  onClick={() => handleStopTool(tool)}
                  className="btn-secondary flex-1 flex items-center justify-center space-x-2"
                >
                  <StopIcon className="h-4 w-4" />
                  <span>Stop</span>
                </button>
              ) : (
                <button
                  onClick={() => handleExecuteTool(tool)}
                  disabled={tool.status === 'error' || isExecuting}
                  className="btn-primary flex-1 flex items-center justify-center space-x-2 disabled:opacity-50 disabled:cursor-not-allowed"
                >
                  <PlayIcon className="h-4 w-4" />
                  <span>Execute</span>
                </button>
              )}
            </div>
          </div>
        ))}
      </div>

      {/* Tool Execution Details */}
      {selectedTool && (
        <div className="card">
          <h3 className="text-lg font-semibold text-foreground mb-4">
            Tool Execution: {selectedTool.name}
          </h3>
          
          {isExecuting ? (
            <div className="space-y-4">
              <div className="flex items-center space-x-2">
                <div className="w-4 h-4 bg-ai-primary rounded-full animate-pulse"></div>
                <span className="text-foreground">Executing tool...</span>
              </div>
              <div className="bg-muted p-4 rounded-lg">
                <div className="text-sm text-muted-foreground">
                  Tool is currently running. This may take a few moments...
                </div>
              </div>
            </div>
          ) : (
            <div className="space-y-4">
              <div className="flex items-center space-x-2">
                <CheckCircleIcon className="h-5 w-5 text-green-500" />
                <span className="text-foreground">Tool execution completed</span>
              </div>
              <div className="bg-muted p-4 rounded-lg">
                <div className="text-sm text-muted-foreground">
                  The tool has been executed successfully. Check the results above.
                </div>
              </div>
            </div>
          )}
        </div>
      )}
    </div>
  );
};
