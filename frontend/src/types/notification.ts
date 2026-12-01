export type NotificationType = 'like' | 'comment';

export interface Notification {
  id: number;
  actorUserId: number;
  actorUserName: string;
  reviewId: number;
  reviewCommentId: number | null;
  mediaId: number;
  mediaType: 'movie' | 'tv';
  mediaTitle: string;
  type: NotificationType;
  isRead: boolean;
  createdAt: string;
}

export interface UnreadNotificationsCountResponse {
  unreadCount: number;
}
