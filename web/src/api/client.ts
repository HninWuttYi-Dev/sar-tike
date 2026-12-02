import type {
  ApiResult,
  AuditLog,
  CreateLetterRequest,
  Letter,
  PagedAuditLogResponse,
  Person,
} from '@/types';

const API_BASE = (import.meta.env.VITE_API_URL as string | undefined)?.replace(/\/$/, '') ?? '';

async function requestJson<T>(path: string, init?: RequestInit): Promise<ApiResult<T>> {
  const res = await fetch(`${API_BASE}${path}`, {
    headers: {
      'Content-Type': 'application/json',
      ...init?.headers,
    },
    ...init,
  });

  const body = (await res.json()) as ApiResult<T>;
  return body;
}

export const api = {
  getPeople: () => requestJson<Person[]>('/api/people'),
  getMailbox: (personId: string) => requestJson<Letter[]>(`/api/people/${encodeURIComponent(personId)}/mailbox`),
  sendLetter: (payload: CreateLetterRequest) =>
    requestJson<Letter>('/api/letters', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
  getAuditLogs: () => requestJson<AuditLog[]>('/api/audit-logs'),
  getAuditLogsPaged: (cursor?: number | null, pageSize = 5) => {
    const params = new URLSearchParams({ pageSize: String(pageSize) });
    if (cursor != null) {
      params.set('cursor', String(cursor));
    }
    return requestJson<PagedAuditLogResponse>(`/api/audit-logs/paged?${params.toString()}`);
  },
};
