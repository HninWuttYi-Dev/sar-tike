export interface ApiResult<T> {
  isSuccess: boolean;
  isFailure: boolean;
  message: string;
  data: T | null;
}

export interface Person {
  id: string;
  name: string;
  mobileNo: string | null;
}

export interface LetterSentEventPayload {
  letterId: string;
  senderId: string;
  receiverId: string;
  title: string;
  notifyReceiver: boolean;
  occurredAtUtc: string;
}

export interface Letter {
  id: string;
  senderId: string;
  senderName: string;
  receiverId: string;
  receiverName: string;
  title: string;
  body: string;
  status: 'AcceptedByPostOffice' | 'Delivered' | string;
  notifyReceiver: boolean;
  createdAt: string;
  deliveredAt: string | null;
  eventPayload?: LetterSentEventPayload | null;
}

export interface CreateLetterRequest {
  senderId: string;
  receiverId: string;
  title: string;
  body: string;
  notifyReceiver: boolean;
}

export type AuditActionCode = 'Sent' | 'Delivered' | 'Notified' | 'Rejected' | string;

export interface AuditLog {
  id: string;
  sequence: number;
  action: AuditActionCode;
  resourceType: string;
  targetId: string;
  targetLookupKey: string;
  actorId: string;
  actorRole: string;
  targetPersonId: string | null;
  targetPersonName: string | null;
  letterTitle: string | null;
  message: string;
  changes: string | null;
  reason: string | null;
  actionDateTime: string;
}

export interface PagedAuditLogResponse {
  items: AuditLog[];
  nextCursor: number | null;
  hasMore: boolean;
  pageSize: number;
}
