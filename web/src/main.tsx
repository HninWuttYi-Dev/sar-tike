import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { InkProvider } from '@/lib/ink/react/provider';
import App from './App';
import './index.css';

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <InkProvider textures patterns>
      <App />
    </InkProvider>
  </StrictMode>,
);
