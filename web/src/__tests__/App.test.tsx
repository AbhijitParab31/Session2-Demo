// About this file: tests for the page with a fake API (fetch is replaced), so no server is needed.
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { App } from '../App';
import { tickets } from './fixtures';

function fakeApi() {
  const fetchMock = vi.fn(async (url: string) => {
    const body = url.startsWith('/api/tickets/summary')
      ? { open: 5, slaBreached: 3 }
      : url.includes('priority=High')
        ? tickets.filter((t) => t.priority === 'High')
        : tickets;
    return new Response(JSON.stringify(body), { status: 200 });
  });
  vi.stubGlobal('fetch', fetchMock);
  return fetchMock;
}

afterEach(() => vi.unstubAllGlobals());

describe('App', () => {
  it('asks the API for one priority when it is chosen', async () => {
    const fetchMock = fakeApi();
    render(<App />);
    await userEvent.selectOptions(await screen.findByLabelText('Priority'), 'High');

    expect(await screen.findByText('VPN drops every hour')).toBeInTheDocument();
    expect(screen.queryByText('Payments API returns 500 errors')).not.toBeInTheDocument();
    expect(fetchMock).toHaveBeenCalledWith('/api/tickets?priority=High');
  });

  it('keeps the summary for all tickets', async () => {
    const fetchMock = fakeApi();
    render(<App />);
    await userEvent.selectOptions(await screen.findByLabelText('Priority'), 'High');
    await screen.findByText('VPN drops every hour');

    const summaryCalls = fetchMock.mock.calls.filter(([url]) => url === '/api/tickets/summary');
    expect(summaryCalls).toHaveLength(1);
    expect(screen.getByText('SLA breached').parentElement).toHaveTextContent('3');
  });
});
