import { Heart, MessageSquareText } from 'lucide-react';
import type { Notification } from '../../types/notification';

interface NotificationItemProps {
  notification: Notification;
  onSelect: (notification: Notification) => void;
  disabled?: boolean;
}

function formatNotificationDate(date: string): string {
  return new Date(date).toLocaleString('en-US', {
    month: 'short',
    day: 'numeric',
    year: 'numeric',
    hour: 'numeric',
    minute: '2-digit',
  });
}

export function NotificationItem({
  notification,
  onSelect,
  disabled = false,
}: NotificationItemProps) {
  const isLike = notification.type === 'like';

  const NotificationIcon = isLike ? Heart : MessageSquareText;

  const actionText = isLike
    ? 'liked your review of'
    : 'commented on your review of';

  return (
    <button
      type="button"
      onClick={() => onSelect(notification)}
      disabled={disabled}
      className={`flex w-full cursor-pointer items-start gap-3 rounded-lg p-3 text-left transition-colors hover:bg-(--surface-hover) disabled:cursor-not-allowed disabled:opacity-50 ${
        notification.isRead ? 'bg-transparent' : 'bg-(--surface-hover)'
      }`}
    >
      <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-full border border-(--rating-border) bg-(--rating-background) text-(--rating-text)">
        <NotificationIcon className="h-5 w-5" strokeWidth={1.5} />
      </div>

      <div className="min-w-0 flex-1">
        <p className="wrap-anywhere text-sm leading-5 text-(--text-secondary)">
          <span className="font-medium text-(--text-primary)">
            {notification.actorUserName}
          </span>{' '}
          {actionText}{' '}
          <span className="font-medium text-(--text-primary)">
            {notification.mediaTitle}
          </span>
          .
        </p>

        <time
          dateTime={notification.createdAt}
          className="mt-1 block text-xs text-(--text-tertiary)"
        >
          {formatNotificationDate(notification.createdAt)}
        </time>
      </div>

      {!notification.isRead && (
        <span
          role="img"
          aria-label="Unread notification"
          className="mt-2 h-2 w-2 shrink-0 rounded-full bg-(--rating-text)"
        />
      )}
    </button>
  );
}
