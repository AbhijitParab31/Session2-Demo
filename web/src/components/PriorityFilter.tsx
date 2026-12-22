// About this file: the Priority drop-down. An empty value means "All".
export const priorities = ['Critical', 'High', 'Medium', 'Low'] as const;

export function PriorityFilter({ value, onChange }: { value: string; onChange: (priority: string) => void }) {
  return (
    <label className="filter">
      Priority{' '}
      <select value={value} onChange={(e) => onChange(e.target.value)}>
        <option value="">All</option>
        {priorities.map((p) => (
          <option key={p} value={p}>
            {p}
          </option>
        ))}
      </select>
    </label>
  );
}
