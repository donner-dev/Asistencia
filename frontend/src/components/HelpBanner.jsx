import { HelpCircle, X } from 'lucide-react';
import { useState } from 'react';

export function HelpBanner({ text }) {
  const [visible, setVisible] = useState(true);
  if (!visible) return null;

  return (
    <div className="help-banner">
      <div style={{ display: 'flex', alignItems: 'center', gap: 10 }}>
        <HelpCircle size={18} style={{ flexShrink: 0 }} />
        <span>{text}</span>
      </div>
      <button
        type="button"
        onClick={() => setVisible(false)}
        style={{ background: 'none', border: 'none', color: 'inherit', padding: 4 }}
        aria-label="Cerrar ayuda"
      >
        <X size={16} />
      </button>
    </div>
  );
}
