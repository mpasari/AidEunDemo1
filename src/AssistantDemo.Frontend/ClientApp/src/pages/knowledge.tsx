import React, { useState } from 'react';
import { 
  BookOpenIcon, 
  PlusIcon, 
  MagnifyingGlassIcon,
  DocumentIcon,
  FolderIcon,
  TrashIcon,
  EyeIcon
} from '@heroicons/react/24/outline';

interface KnowledgeStore {
  id: string;
  name: string;
  description: string;
  type: string;
  documentCount: number;
  totalSize: string;
  lastUpdated: Date;
  status: 'active' | 'indexing' | 'error';
}

interface Document {
  id: string;
  name: string;
  type: string;
  size: string;
  uploadedAt: Date;
  status: 'processed' | 'processing' | 'error';
}

const mockKnowledgeStores: KnowledgeStore[] = [
  {
    id: '1',
    name: 'Company Documentation',
    description: 'Internal company policies, procedures, and guidelines',
    type: 'General',
    documentCount: 45,
    totalSize: '2.3 GB',
    lastUpdated: new Date(Date.now() - 1000 * 60 * 60 * 2),
    status: 'active'
  },
  {
    id: '2',
    name: 'Technical Knowledge Base',
    description: 'Technical documentation, API references, and code examples',
    type: 'Technical',
    documentCount: 128,
    totalSize: '5.7 GB',
    lastUpdated: new Date(Date.now() - 1000 * 60 * 60 * 6),
    status: 'active'
  },
  {
    id: '3',
    name: 'Research Papers',
    description: 'Academic research papers and industry reports',
    type: 'Research',
    documentCount: 23,
    totalSize: '1.8 GB',
    lastUpdated: new Date(Date.now() - 1000 * 60 * 60 * 24),
    status: 'indexing'
  }
];

const mockDocuments: Document[] = [
  {
    id: '1',
    name: 'Employee Handbook 2024.pdf',
    type: 'PDF',
    size: '2.4 MB',
    uploadedAt: new Date(Date.now() - 1000 * 60 * 60 * 24),
    status: 'processed'
  },
  {
    id: '2',
    name: 'API Documentation.docx',
    type: 'Word',
    size: '1.8 MB',
    uploadedAt: new Date(Date.now() - 1000 * 60 * 60 * 12),
    status: 'processed'
  },
  {
    id: '3',
    name: 'Q4 Financial Report.xlsx',
    type: 'Excel',
    size: '3.2 MB',
    uploadedAt: new Date(Date.now() - 1000 * 60 * 60 * 6),
    status: 'processing'
  }
];

export const KnowledgePage: React.FC = () => {
  const [activeTab, setActiveTab] = useState<'stores' | 'documents'>('stores');
  const [searchTerm, setSearchTerm] = useState('');

  const getStatusColor = (status: string) => {
    switch (status) {
      case 'active':
      case 'processed':
        return 'text-green-600 bg-green-100 dark:bg-green-900/20';
      case 'indexing':
      case 'processing':
        return 'text-blue-600 bg-blue-100 dark:bg-blue-900/20';
      case 'error':
        return 'text-red-600 bg-red-100 dark:bg-red-100/20';
      default:
        return 'text-gray-600 bg-gray-100 dark:bg-gray-900/20';
    }
  };

  const getStatusText = (status: string) => {
    switch (status) {
      case 'active':
        return 'Active';
      case 'indexing':
        return 'Indexing';
      case 'error':
        return 'Error';
      case 'processed':
        return 'Processed';
      case 'processing':
        return 'Processing';
      default:
        return 'Unknown';
    }
  };

  const filteredStores = mockKnowledgeStores.filter(store =>
    store.name.toLowerCase().includes(searchTerm.toLowerCase()) ||
    store.description.toLowerCase().includes(searchTerm.toLowerCase())
  );

  const filteredDocuments = mockDocuments.filter(doc =>
    doc.name.toLowerCase().includes(searchTerm.toLowerCase())
  );

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-foreground">Knowledge Management</h1>
          <p className="text-muted-foreground">
            Manage your knowledge stores and documents
          </p>
        </div>
        <button className="btn-primary flex items-center space-x-2">
          <PlusIcon className="h-4 w-4" />
          <span>Add New</span>
        </button>
      </div>

      {/* Search */}
      <div className="relative">
        <MagnifyingGlassIcon className="absolute left-3 top-1/2 transform -translate-y-1/2 h-5 w-5 text-muted-foreground" />
        <input
          type="text"
          placeholder="Search knowledge stores and documents..."
          value={searchTerm}
          onChange={(e) => setSearchTerm(e.target.value)}
          className="input pl-10 w-full"
        />
      </div>

      {/* Tabs */}
      <div className="border-b border-border">
        <nav className="-mb-px flex space-x-8">
          <button
            onClick={() => setActiveTab('stores')}
            className={`py-2 px-1 border-b-2 font-medium text-sm ${
              activeTab === 'stores'
                ? 'border-ai-primary text-ai-primary'
                : 'border-transparent text-muted-foreground hover:text-foreground hover:border-border'
            }`}
          >
            Knowledge Stores ({mockKnowledgeStores.length})
          </button>
          <button
            onClick={() => setActiveTab('documents')}
            className={`py-2 px-1 border-b-2 font-medium text-sm ${
              activeTab === 'documents'
                ? 'border-ai-primary text-ai-primary'
                : 'border-transparent text-muted-foreground hover:text-foreground hover:border-border'
            }`}
          >
            Documents ({mockDocuments.length})
          </button>
        </nav>
      </div>

      {/* Content */}
      {activeTab === 'stores' && (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {filteredStores.map((store) => (
            <div key={store.id} className="card hover:shadow-md transition-shadow">
              <div className="flex items-start justify-between mb-4">
                <div className="flex items-center space-x-2">
                  <BookOpenIcon className="h-6 w-6 text-ai-primary" />
                  <h3 className="text-lg font-semibold text-foreground">{store.name}</h3>
                </div>
                <span className={`px-2 py-1 rounded-full text-xs font-medium ${getStatusColor(store.status)}`}>
                  {getStatusText(store.status)}
                </span>
              </div>
              
              <p className="text-sm text-muted-foreground mb-4">{store.description}</p>
              
              <div className="space-y-2 mb-4">
                <div className="flex items-center justify-between text-sm">
                  <span className="text-muted-foreground">Type:</span>
                  <span className="font-medium text-foreground">{store.type}</span>
                </div>
                <div className="flex items-center justify-between text-sm">
                  <span className="text-muted-foreground">Documents:</span>
                  <span className="font-medium text-foreground">{store.documentCount}</span>
                </div>
                <div className="flex items-center justify-between text-sm">
                  <span className="text-muted-foreground">Size:</span>
                  <span className="font-medium text-foreground">{store.totalSize}</span>
                </div>
                <div className="flex items-center justify-between text-sm">
                  <span className="text-muted-foreground">Updated:</span>
                  <span className="font-medium text-foreground">
                    {store.lastUpdated.toLocaleDateString()}
                  </span>
                </div>
              </div>
              
              <div className="flex space-x-2">
                <button className="btn-primary flex-1 flex items-center justify-center space-x-2">
                  <EyeIcon className="h-4 w-4" />
                  <span>View</span>
                </button>
                <button className="btn-secondary flex items-center justify-center p-2">
                  <PlusIcon className="h-4 w-4" />
                </button>
              </div>
            </div>
          ))}
        </div>
      )}

      {activeTab === 'documents' && (
        <div className="space-y-4">
          {filteredDocuments.map((document) => (
            <div key={document.id} className="card flex items-center justify-between">
              <div className="flex items-center space-x-4">
                <div className="flex items-center space-x-2">
                  <DocumentIcon className="h-6 w-6 text-ai-primary" />
                  <div>
                    <h3 className="font-medium text-foreground">{document.name}</h3>
                    <div className="flex items-center space-x-4 text-sm text-muted-foreground">
                      <span>{document.type}</span>
                      <span>{document.size}</span>
                      <span>Uploaded {document.uploadedAt.toLocaleDateString()}</span>
                    </div>
                  </div>
                </div>
              </div>
              
              <div className="flex items-center space-x-2">
                <span className={`px-2 py-1 rounded-full text-xs font-medium ${getStatusColor(document.status)}`}>
                  {getStatusText(document.status)}
                </span>
                <button className="btn-primary p-2">
                  <EyeIcon className="h-4 w-4" />
                </button>
                <button className="btn-secondary p-2">
                  <TrashIcon className="h-4 w-4" />
                </button>
              </div>
            </div>
          ))}
        </div>
      )}

      {/* Empty State */}
      {activeTab === 'stores' && filteredStores.length === 0 && (
        <div className="text-center py-12">
          <BookOpenIcon className="mx-auto h-12 w-12 text-muted-foreground" />
          <h3 className="mt-2 text-sm font-medium text-foreground">No knowledge stores found</h3>
          <p className="mt-1 text-sm text-muted-foreground">
            {searchTerm ? 'Try adjusting your search terms.' : 'Get started by creating your first knowledge store.'}
          </p>
        </div>
      )}

      {activeTab === 'documents' && filteredDocuments.length === 0 && (
        <div className="text-center py-12">
          <DocumentIcon className="mx-auto h-12 w-12 text-muted-foreground" />
          <h3 className="mt-2 text-sm font-medium text-foreground">No documents found</h3>
          <p className="mt-1 text-sm text-muted-foreground">
            {searchTerm ? 'Try adjusting your search terms.' : 'Upload your first document to get started.'}
          </p>
        </div>
      )}
    </div>
  );
};
