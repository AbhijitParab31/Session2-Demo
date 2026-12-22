// About this file: tests for the Priority drop-down.
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
import { PriorityFilter } from '../components/PriorityFilter';

describe('PriorityFilter', () => {
  it('offers All and the four priorities', () => {
    render(<PriorityFilter value="" onChange={() => {}} />);
    const names = screen.getAllByRole('option').map((o) => o.textContent);
    expect(names).toEqual(['All', 'Critical', 'High', 'Medium', 'Low']);
  });

  it('reports the priority that is chosen', async () => {
    const onChange = vi.fn();
    render(<PriorityFilter value="" onChange={onChange} />);
    await userEvent.selectOptions(screen.getByLabelText('Priority'), 'High');
    expect(onChange).toHaveBeenCalledWith('High');
  });
});
