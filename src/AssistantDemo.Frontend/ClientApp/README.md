# Enterprise AI Assistant Frontend

This is the React frontend for the Enterprise AI Assistant application.

## Features

- **Persona-based Authentication**: Switch between different user personas for testing
- **Chat Interface**: Interactive chat with the AI assistant
- **Tool Testing**: Test and manage AI tools and integrations
- **Knowledge Management**: Browse and manage knowledge stores and documents
- **Settings**: User preferences and system configuration
- **Responsive Design**: Works on desktop and mobile devices
- **Dark/Light Theme**: Toggle between themes or use system preference

## Tech Stack

- **React 18** with TypeScript
- **Vite** for fast development and building
- **Tailwind CSS** for styling
- **React Router** for navigation
- **React Query** for data fetching
- **Zustand** for state management
- **Heroicons** for icons
- **Framer Motion** for animations

## Prerequisites

- Node.js 18+ 
- npm or yarn

## Development Setup

1. **Install Dependencies**
   ```bash
   npm install
   ```

2. **Start Development Server**
   ```bash
   npm run dev
   ```
   The app will be available at http://localhost:3000

3. **Build for Production**
   ```bash
   npm run build
   ```

4. **Preview Production Build**
   ```bash
   npm run preview
   ```

## Project Structure

```
src/
├── components/          # Reusable UI components
│   ├── ui/             # Basic UI components
│   ├── layout.tsx      # Main layout with navigation
│   └── protected-route.tsx
├── contexts/           # React contexts
│   ├── auth-context.tsx    # Authentication context
│   └── theme-provider.tsx  # Theme management
├── pages/              # Page components
│   ├── chat.tsx        # Chat interface
│   ├── tools.tsx       # Tool testing
│   ├── knowledge.tsx   # Knowledge management
│   ├── settings.tsx    # User settings
│   └── login.tsx       # Login page
├── App.tsx             # Main app component
├── main.tsx            # App entry point
└── index.css           # Global styles and Tailwind
```

## Available Scripts

- `npm run dev` - Start development server
- `npm run build` - Build for production
- `npm run preview` - Preview production build
- `npm run lint` - Run ESLint

## Development Notes

- The frontend uses mock data for development
- Persona switching is simulated for testing purposes
- API integration points are prepared for backend connection
- All components are fully responsive and accessible

## Building with .NET

The frontend is integrated with the .NET backend using SPA services. When building the .NET project:

1. The frontend will be built automatically
2. Static files will be served from the `wwwroot` directory
3. API calls are proxied to the backend during development

## Customization

- **Themes**: Modify colors in `tailwind.config.js` and CSS variables in `index.css`
- **Personas**: Add new personas in `auth-context.tsx`
- **Tools**: Extend the tools list in `tools.tsx`
- **Styling**: Use Tailwind CSS classes or extend with custom CSS
