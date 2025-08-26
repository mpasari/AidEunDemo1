import React, { useState } from 'react';
import { 
  Cog6ToothIcon, 
  UserIcon, 
  BellIcon, 
  ShieldCheckIcon,
  LanguageIcon,
  ComputerDesktopIcon
} from '@heroicons/react/24/outline';
import { useAuth } from '@/contexts/auth-context';
import { useTheme } from '@/components/theme-provider';

export const SettingsPage: React.FC = () => {
  const { currentPersona, switchPersona, getMockPersonas } = useAuth();
  const { theme, setTheme } = useTheme();
  const [activeTab, setActiveTab] = useState<'profile' | 'preferences' | 'security' | 'notifications'>('profile');
  const [notifications, setNotifications] = useState({
    email: true,
    push: false,
    sms: false,
    chat: true
  });

  const personas = getMockPersonas();

  const handlePersonaSwitch = (persona: any) => {
    switchPersona(persona);
  };

  const handleThemeChange = (newTheme: 'light' | 'dark' | 'system') => {
    setTheme(newTheme);
  };

  const handleNotificationChange = (type: keyof typeof notifications) => {
    setNotifications(prev => ({
      ...prev,
      [type]: !prev[type]
    }));
  };

  const tabs = [
    { id: 'profile', name: 'Profile', icon: UserIcon },
    { id: 'preferences', name: 'Preferences', icon: Cog6ToothIcon },
    { id: 'security', name: 'Security', icon: ShieldCheckIcon },
    { id: 'notifications', name: 'Notifications', icon: BellIcon },
  ];

  return (
    <div className="space-y-6">
      {/* Header */}
      <div>
        <h1 className="text-2xl font-bold text-foreground">Settings</h1>
        <p className="text-muted-foreground">
          Manage your account settings and preferences
        </p>
      </div>

      {/* Tabs */}
      <div className="border-b border-border">
        <nav className="-mb-px flex space-x-8">
          {tabs.map((tab) => (
            <button
              key={tab.id}
              onClick={() => setActiveTab(tab.id as any)}
              className={`py-2 px-1 border-b-2 font-medium text-sm flex items-center space-x-2 ${
                activeTab === tab.id
                  ? 'border-ai-primary text-ai-primary'
                  : 'border-transparent text-muted-foreground hover:text-foreground hover:border-border'
              }`}
            >
              <tab.icon className="h-4 w-4" />
              <span>{tab.name}</span>
            </button>
          ))}
        </nav>
      </div>

      {/* Content */}
      <div className="max-w-2xl">
        {activeTab === 'profile' && (
          <div className="space-y-6">
            <div className="card">
              <h3 className="text-lg font-semibold text-foreground mb-4">Current Persona</h3>
              <div className="flex items-center space-x-4 p-4 bg-muted rounded-lg">
                <div className="text-3xl">{currentPersona?.avatar}</div>
                <div>
                  <div className="font-medium text-foreground">{currentPersona?.name}</div>
                  <div className="text-sm text-muted-foreground">{currentPersona?.role}</div>
                  <div className="text-xs text-muted-foreground">Tenant: {currentPersona?.tenantId}</div>
                </div>
              </div>
            </div>

            <div className="card">
              <h3 className="text-lg font-semibold text-foreground mb-4">Switch Persona</h3>
              <div className="grid grid-cols-1 gap-3">
                {personas.map((persona) => (
                  <button
                    key={persona.id}
                    onClick={() => handlePersonaSwitch(persona)}
                    disabled={persona.id === currentPersona?.id}
                    className={`flex items-center space-x-3 p-3 rounded-lg border transition-colors ${
                      persona.id === currentPersona?.id
                        ? 'border-ai-primary bg-ai-primary/10 cursor-not-allowed'
                        : 'border-border hover:border-ai-primary hover:bg-ai-primary/5'
                    }`}
                  >
                    <div className="text-2xl">{persona.avatar}</div>
                    <div className="text-left">
                      <div className="font-medium text-foreground">{persona.name}</div>
                      <div className="text-sm text-muted-foreground">{persona.role}</div>
                    </div>
                    {persona.id === currentPersona?.id && (
                      <div className="ml-auto text-ai-primary text-sm font-medium">Current</div>
                    )}
                  </button>
                ))}
              </div>
            </div>
          </div>
        )}

        {activeTab === 'preferences' && (
          <div className="space-y-6">
            <div className="card">
              <h3 className="text-lg font-semibold text-foreground mb-4">Theme Settings</h3>
              <div className="space-y-4">
                <div className="flex items-center justify-between">
                  <div className="flex items-center space-x-2">
                    <ComputerDesktopIcon className="h-5 w-5 text-muted-foreground" />
                    <span className="text-foreground">Theme</span>
                  </div>
                  <select
                    value={theme}
                    onChange={(e) => handleThemeChange(e.target.value as 'light' | 'dark' | 'system')}
                    className="input w-32"
                  >
                    <option value="light">Light</option>
                    <option value="dark">Dark</option>
                    <option value="system">System</option>
                  </select>
                </div>
                
                <div className="text-sm text-muted-foreground">
                  Choose your preferred theme. System will automatically match your operating system preference.
                </div>
              </div>
            </div>

            <div className="card">
              <h3 className="text-lg font-semibold text-foreground mb-4">Language & Region</h3>
              <div className="space-y-4">
                <div className="flex items-center justify-between">
                  <div className="flex items-center space-x-2">
                    <LanguageIcon className="h-5 w-5 text-muted-foreground" />
                    <span className="text-foreground">Language</span>
                  </div>
                  <select className="input w-32">
                    <option value="en">English</option>
                    <option value="es">Spanish</option>
                    <option value="fr">French</option>
                    <option value="de">German</option>
                  </select>
                </div>
                
                <div className="text-sm text-muted-foreground">
                  Language changes will be applied after refreshing the page.
                </div>
              </div>
            </div>
          </div>
        )}

        {activeTab === 'security' && (
          <div className="space-y-6">
            <div className="card">
              <h3 className="text-lg font-semibold text-foreground mb-4">Security Settings</h3>
              <div className="space-y-4">
                <div className="flex items-center justify-between">
                  <div className="flex items-center space-x-2">
                    <ShieldCheckIcon className="h-5 w-5 text-muted-foreground" />
                    <span className="text-foreground">Two-Factor Authentication</span>
                  </div>
                  <button className="btn-primary">Enable</button>
                </div>
                
                <div className="flex items-center justify-between">
                  <div className="flex items-center space-x-2">
                    <ShieldCheckIcon className="h-5 w-5 text-muted-foreground" />
                    <span className="text-foreground">Session Timeout</span>
                  </div>
                  <select className="input w-32">
                    <option value="30">30 minutes</option>
                    <option value="60">1 hour</option>
                    <option value="120">2 hours</option>
                    <option value="480">8 hours</option>
                  </select>
                </div>
                
                <div className="text-sm text-muted-foreground">
                  Configure security settings to protect your account.
                </div>
              </div>
            </div>
          </div>
        )}

        {activeTab === 'notifications' && (
          <div className="space-y-6">
            <div className="card">
              <h3 className="text-lg font-semibold text-foreground mb-4">Notification Preferences</h3>
              <div className="space-y-4">
                {Object.entries(notifications).map(([key, value]) => (
                  <div key={key} className="flex items-center justify-between">
                    <div className="flex items-center space-x-2">
                      <BellIcon className="h-5 w-5 text-muted-foreground" />
                      <span className="text-foreground capitalize">{key} Notifications</span>
                    </div>
                    <button
                      onClick={() => handleNotificationChange(key as keyof typeof notifications)}
                      className={`relative inline-flex h-6 w-11 items-center rounded-full transition-colors ${
                        value ? 'bg-ai-primary' : 'bg-muted'
                      }`}
                    >
                      <span
                        className={`inline-block h-4 w-4 transform rounded-full bg-white transition-transform ${
                          value ? 'translate-x-6' : 'translate-x-1'
                        }`}
                      />
                    </button>
                  </div>
                ))}
                
                <div className="text-sm text-muted-foreground">
                  Choose which types of notifications you'd like to receive.
                </div>
              </div>
            </div>
          </div>
        )}
      </div>
    </div>
  );
};
