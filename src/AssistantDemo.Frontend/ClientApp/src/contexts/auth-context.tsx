import React, { createContext, useContext, useState, useEffect, ReactNode } from 'react';

export interface Persona {
  id: string;
  name: string;
  role: string;
  avatar: string;
  permissions: string[];
  tenantId: string;
}

export interface AuthState {
  isAuthenticated: boolean;
  currentPersona: Persona | null;
  token: string | null;
  isLoading: boolean;
}

interface AuthContextType extends AuthState {
  login: (persona: Persona) => void;
  logout: () => void;
  switchPersona: (persona: Persona) => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

// Mock personas for development
const mockPersonas: Persona[] = [
  {
    id: '1',
    name: 'Alex Developer',
    role: 'Software Developer',
    avatar: '👨‍💻',
    permissions: ['chat', 'tools', 'knowledge:read'],
    tenantId: 'tenant1'
  },
  {
    id: '2',
    name: 'Sarah Manager',
    role: 'Product Manager',
    avatar: '👩‍💼',
    permissions: ['chat', 'tools', 'knowledge:full', 'analytics'],
    tenantId: 'tenant1'
  },
  {
    id: '3',
    name: 'Mike Admin',
    role: 'System Administrator',
    avatar: '👨‍🔧',
    permissions: ['chat', 'tools', 'knowledge:full', 'analytics', 'admin'],
    tenantId: 'tenant1'
  }
];

export const AuthProvider: React.FC<{ children: ReactNode }> = ({ children }) => {
  const [authState, setAuthState] = useState<AuthState>({
    isAuthenticated: false,
    currentPersona: null,
    token: null,
    isLoading: true,
  });

  useEffect(() => {
    // Check for existing session
    const token = localStorage.getItem('assistant-demo-token');
    const personaId = localStorage.getItem('assistant-demo-persona-id');
    
    if (token && personaId) {
      const persona = mockPersonas.find(p => p.id === personaId);
      if (persona) {
        setAuthState({
          isAuthenticated: true,
          currentPersona: persona,
          token,
          isLoading: false,
        });
        return;
      }
    }
    
    setAuthState(prev => ({ ...prev, isLoading: false }));
  }, []);

  const login = (persona: Persona) => {
    const token = `mock-token-${persona.id}-${Date.now()}`;
    localStorage.setItem('assistant-demo-token', token);
    localStorage.setItem('assistant-demo-persona-id', persona.id);
    
    setAuthState({
      isAuthenticated: true,
      currentPersona: persona,
      token,
      isLoading: false,
    });
  };

  const logout = () => {
    localStorage.removeItem('assistant-demo-token');
    localStorage.removeItem('assistant-demo-persona-id');
    
    setAuthState({
      isAuthenticated: false,
      currentPersona: null,
      token: null,
      isLoading: false,
    });
  };

  const switchPersona = (persona: Persona) => {
    login(persona);
  };

  const value: AuthContextType = {
    ...authState,
    login,
    logout,
    switchPersona,
  };

  return (
    <AuthContext.Provider value={value}>
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = (): AuthContextType => {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
};

export const getMockPersonas = (): Persona[] => mockPersonas;
