import { useState } from 'react';
import { Checkbox, Select } from 'antd';
import type { Tag } from '../../ClientShared/api';
import { ImageButton } from './ImageButton';

export function TagFilter({ tags, onSearch }: { tags: Tag[]; onSearch: (tagIds: string[]) => void }) {
  const [selected, setSelected] = useState<string[]>([]);
  const [auto, setAuto] = useState(false);

  const change = (tagIds: string[]) => {
    setSelected(tagIds);
    if (auto) onSearch(tagIds);
  };

  return (
    <div className="tag-filter">
      <label className="tag-filter-label">Etiquetas de Búsqueda</label>
      <div className="tag-filter-input-row">
        <div className="tag-filter-select-wrapper">
          <Select
            mode="multiple"
            suffixIcon={null}
            className="tag-filter-select"
            placeholder="Filtrar por etiquetas..."
            options={tags.map(t => ({ value: t.id, label: t.name }))}
            value={selected}
            onChange={change}
            showSearch={{ optionFilterProp: 'label' }}
            allowClear={{ clearIcon: <img src="img/icons8-cancel-94.png" alt="limpiar" className="tag-filter-clear" /> }}
          />
        </div>
        <div className="tag-filter-controls">
          {!auto && (
            <ImageButton className="btn-search" image="img/icons8-search-96.png" onClick={() => onSearch(selected)}>
              Buscar
            </ImageButton>
          )}
          <Checkbox checked={auto} onChange={e => setAuto(e.target.checked)}>Búsqueda automática</Checkbox>
        </div>
      </div>
    </div>
  );
}
