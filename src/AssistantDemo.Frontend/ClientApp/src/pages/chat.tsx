import React, { useState, useRef, useEffect } from 'react';
import { PaperAirplaneIcon, StopIcon } from '@heroicons/react/24/outline';
import { useAuth } from '@/contexts/auth-context';

interface Message {
  id: string;
  role: 'user' | 'assistant';
  content: string;
  timestamp: Date;
  isLoading?: boolean;
}

export const ChatPage: React.FC = () => {
  const { currentPersona } = useAuth();
  const [messages, setMessages] = useState<Message[]>([
    {
      id: '1',
      role: 'assistant',
      content: `Hello ${currentPersona?.name}! I'm your AI assistant. How can I help you today?`,
      timestamp: new Date(),
    },
  ]);
  const [inputValue, setInputValue] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const messagesEndRef = useRef<HTMLDivElement>(null);

  const scrollToBottom = () => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  };

  useEffect(() => {
    scrollToBottom();
  }, [messages]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!inputValue.trim() || isLoading) return;

    const userMessage: Message = {
      id: Date.now().toString(),
      role: 'user',
      content: inputValue,
      timestamp: new Date(),
    };

    setMessages(prev => [...prev, userMessage]);
    setInputValue('');
    setIsLoading(true);

    // Simulate AI response
    setTimeout(() => {
      const aiResponse: Message = {
        id: (Date.now() + 1).toString(),
        role: 'assistant',
        content: generateMockResponse(inputValue),
        timestamp: new Date(),
      };
      setMessages(prev => [...prev, aiResponse]);
      setIsLoading(false);
    }, 1000 + Math.random() * 2000); // Random delay between 1-3 seconds
  };

  const generateMockResponse = (userInput: string): string => {
    const responses = [
      "I understand you're asking about that. Let me help you with some information and suggestions.",
      "That's an interesting question! Based on my knowledge, here's what I can tell you...",
      "I can help you with that. Let me break it down into manageable steps...",
      "Great question! Here are some insights and recommendations...",
      "I'd be happy to assist you with that. Let me provide some guidance...",
    ];
    
    const randomResponse = responses[Math.floor(Math.random() * responses.length)];
    const followUp = "\n\nIs there anything specific about this you'd like me to elaborate on?";
    
    return randomResponse + followUp;
  };

  const stopGeneration = () => {
    setIsLoading(false);
  };

  return (
    <div className="h-full flex flex-col">
      {/* Header */}
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-2xl font-bold text-foreground">Chat with AI Assistant</h1>
          <p className="text-muted-foreground">
            Ask me anything! I'm here to help with your questions and tasks.
          </p>
        </div>
        <div className="flex items-center space-x-2">
          <div className="text-2xl">{currentPersona?.avatar}</div>
          <div className="text-sm">
            <div className="font-medium text-foreground">{currentPersona?.name}</div>
            <div className="text-muted-foreground">{currentPersona?.role}</div>
          </div>
        </div>
      </div>

      {/* Messages */}
      <div className="flex-1 overflow-y-auto space-y-4 mb-4">
        {messages.map((message) => (
          <div
            key={message.id}
            className={`chat-message ${
              message.role === 'user' ? 'chat-message-user' : 'chat-message-assistant'
            }`}
          >
            <div className="flex items-start space-x-3">
              <div className="flex-shrink-0">
                <div className="text-2xl">
                  {message.role === 'user' ? currentPersona?.avatar : '🤖'}
                </div>
              </div>
              <div className="flex-1 min-w-0">
                <div className="text-sm font-medium text-foreground mb-1">
                  {message.role === 'user' ? currentPersona?.name : 'AI Assistant'}
                </div>
                <div className="text-sm text-foreground whitespace-pre-wrap">
                  {message.content}
                </div>
                <div className="text-xs text-muted-foreground mt-2">
                  {message.timestamp.toLocaleTimeString()}
                </div>
              </div>
            </div>
          </div>
        ))}
        
        {isLoading && (
          <div className="chat-message chat-message-assistant">
            <div className="flex items-start space-x-3">
              <div className="flex-shrink-0">
                <div className="text-2xl">🤖</div>
              </div>
              <div className="flex-1">
                <div className="text-sm font-medium text-foreground mb-1">AI Assistant</div>
                <div className="flex items-center space-x-2">
                  <div className="flex space-x-1">
                    <div className="w-2 h-2 bg-ai-primary rounded-full animate-bounce"></div>
                    <div className="w-2 h-2 bg-ai-primary rounded-full animate-bounce" style={{ animationDelay: '0.1s' }}></div>
                    <div className="w-2 h-2 bg-ai-primary rounded-full animate-bounce" style={{ animationDelay: '0.2s' }}></div>
                  </div>
                  <span className="text-sm text-muted-foreground">Thinking...</span>
                </div>
              </div>
            </div>
          </div>
        )}
        
        <div ref={messagesEndRef} />
      </div>

      {/* Input Form */}
      <div className="border-t border-border pt-4">
        <form onSubmit={handleSubmit} className="flex space-x-4">
          <div className="flex-1">
            <input
              type="text"
              value={inputValue}
              onChange={(e) => setInputValue(e.target.value)}
              placeholder="Type your message here..."
              className="input w-full"
              disabled={isLoading}
            />
          </div>
          <div className="flex space-x-2">
            {isLoading ? (
              <button
                type="button"
                onClick={stopGeneration}
                className="btn-secondary flex items-center space-x-2"
              >
                <StopIcon className="h-4 w-4" />
                <span>Stop</span>
              </button>
            ) : (
              <button
                type="submit"
                disabled={!inputValue.trim()}
                className="btn-primary flex items-center space-x-2 disabled:opacity-50 disabled:cursor-not-allowed"
              >
                <PaperAirplaneIcon className="h-4 w-4" />
                <span>Send</span>
              </button>
            )}
          </div>
        </form>
        
        <div className="mt-2 text-xs text-muted-foreground">
          Press Enter to send, Shift+Enter for new line
        </div>
      </div>
    </div>
  );
};
