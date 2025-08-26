import React from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth, getMockPersonas } from '@/contexts/auth-context';
import { useTheme } from '@/components/theme-provider';
import { SunIcon, MoonIcon, ComputerDesktopIcon } from '@heroicons/react/24/outline';

export const LoginPage: React.FC = () => {
  const { login } = useAuth();
  const { theme, setTheme } = useTheme();
  const navigate = useNavigate();
  const personas = getMockPersonas();

  const handlePersonaSelect = (persona: any) => {
    login(persona);
    navigate('/chat');
  };

  const toggleTheme = () => {
    if (theme === 'light') setTheme('dark');
    else if (theme === 'dark') setTheme('system');
    else setTheme('light');
  };

  return (
    <div className="min-h-screen bg-background flex flex-col justify-center py-12 sm:px-6 lg:px-8">
      {/* Theme toggle */}
      <div className="absolute top-4 right-4">
        <button
          onClick={toggleTheme}
          className="p-2 rounded-md text-gray-400 hover:text-gray-500 hover:bg-gray-100 dark:hover:bg-gray-800"
        >
          {theme === 'light' && <SunIcon className="h-5 w-5" />}
          {theme === 'dark' && <MoonIcon className="h-5 w-5" />}
          {theme === 'system' && <ComputerDesktopIcon className="h-5 w-5" />}
        </button>
      </div>

      <div className="sm:mx-auto sm:w-full sm:max-w-md">
        <div className="text-center">
          <h1 className="text-4xl font-bold text-foreground mb-2">🤖</h1>
          <h2 className="text-3xl font-bold text-foreground">
            Enterprise AI Assistant
          </h2>
          <p className="mt-2 text-sm text-muted-foreground">
            Choose your persona to get started
          </p>
        </div>
      </div>

      <div className="mt-8 sm:mx-auto sm:w-full sm:max-w-lg">
        <div className="bg-card py-8 px-4 shadow sm:rounded-lg sm:px-10 border border-border">
          <div className="space-y-6">
            <div className="grid grid-cols-1 gap-4">
              {personas.map((persona) => (
                <button
                  key={persona.id}
                  onClick={() => handlePersonaSelect(persona)}
                  className="relative flex items-center p-4 border border-border rounded-lg hover:border-ai-primary hover:bg-ai-primary/5 transition-all duration-200 group"
                >
                  <div className="flex-shrink-0">
                    <div className="text-3xl">{persona.avatar}</div>
                  </div>
                  <div className="ml-4 flex-1 text-left">
                    <div className="text-lg font-medium text-foreground group-hover:text-ai-primary">
                      {persona.name}
                    </div>
                    <div className="text-sm text-muted-foreground">
                      {persona.role}
                    </div>
                    <div className="mt-1 flex flex-wrap gap-1">
                      {persona.permissions.map((permission) => (
                        <span
                          key={permission}
                          className="inline-flex items-center px-2 py-1 rounded-full text-xs font-medium bg-ai-primary/10 text-ai-primary"
                        >
                          {permission}
                        </span>
                      ))}
                    </div>
                  </div>
                  <div className="ml-4 opacity-0 group-hover:opacity-100 transition-opacity">
                    <svg
                      className="h-5 w-5 text-ai-primary"
                      fill="none"
                      viewBox="0 0 24 24"
                      stroke="currentColor"
                    >
                      <path
                        strokeLinecap="round"
                        strokeLinejoin="round"
                        strokeWidth={2}
                        d="M9 5l7 7-7 7"
                      />
                    </svg>
                  </div>
                </button>
              ))}
            </div>

            <div className="mt-6 text-center">
              <p className="text-xs text-muted-foreground">
                This is a demo application. Choose any persona to explore the AI Assistant features.
              </p>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};
