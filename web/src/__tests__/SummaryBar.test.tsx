// About this file: tests for the summary boxes.
import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { SummaryBar } from '../components/SummaryBar';

describe('SummaryBar', () => {
  it('shows the open and breached numbers', () => {
    render(<SummaryBar summary={{ open: 5, slaBreached: 3 }} />);
    expect(screen.getByText('Open').parentElement).toHaveTextContent('5');
    expect(screen.getByText('SLA breached').parentElement).toHaveTextContent('3');
  });
});
