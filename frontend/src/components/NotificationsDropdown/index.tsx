import { Bell, CheckCheck, RefreshCw } from 'lucide-react';
import { useEffect, useRef, useState } from 'react';
import { useNavigate } from 'react-router';
import { NotificationItem } from '../NotificationItem';
import {
  getNotifications,
  markAllNotificationsAsRead,
  markNotificationAsRead,
} from '../../services/notificationService';
import type { Notification } from '../../types/notification';

interface NotificationsDropdownProps {
  token: string;
  unreadCount: number;
  onClose: () => void;
  onUnreadCountRefresh: () => void;
}

export function NotificationsDropdown({
  token,
  unreadCount,
  onClose,
  onUnreadCountRefresh,
}: NotificationsDropdownProps) {
  const navigate = useNavigate();
  const isMounted = useRef(false);

  const [notifications, setNotifications] = useState<Notification[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [loadError, setLoadError] = useState('');
  const [actionError, setActionError] = useState('');
  const [requestVersion, setRequestVersion] = useState(0);

  useEffect(() => {
    isMounted.current = true;

    return () => {
      isMounted.current = false;
    };
  }, []);

  useEffect(() => {
    let ignore = false;

    async function loadNotifications() {
      try {
        const data = await getNotifications(token);

        if (!ignore) {
          setNotifications(data);
        }
      } catch {
        if (!ignore) {
          setLoadError('Failed to load notifications.');
        }
      } finally {
        if (!ignore) {
          setIsLoading(false);
        }
      }
    }

    void loadNotifications();

    return () => {
      ignore = true;
    };
  }, [token, requestVersion]);

  function handleRetry() {
    setIsLoading(true);
    setLoadError('');
    setActionError('');
    setRequestVersion((previousVersion) => previousVersion + 1);
  }

  async function handleNotificationSelect(notification: Notification) {
    if (isSubmitting) {
      return;
    }

    setActionError('');

    if (notification.isRead) {
      onClose();
      navigate(`/reviews/${notification.reviewId}`);
      return;
    }

    setIsSubmitting(true);

    try {
      await markNotificationAsRead(notification.id, token);

      if (!isMounted.current) {
        return;
      }

      setNotifications((previousNotifications) =>
        previousNotifications.map((item) =>
          item.id === notification.id ? { ...item, isRead: true } : item,
        ),
      );

      onUnreadCountRefresh();
      onClose();

      navigate(`/reviews/${notification.reviewId}`);
    } catch {
      if (isMounted.current) {
        setActionError(
          'Failed to mark notification as read. Please try again.',
        );
      }
    } finally {
      if (isMounted.current) {
        setIsSubmitting(false);
      }
    }
  }

  async function handleMarkAllAsRead() {
    if (isSubmitting || unreadCount === 0) {
      return;
    }

    setIsSubmitting(true);
    setActionError('');

    try {
      await markAllNotificationsAsRead(token);

      if (!isMounted.current) {
        return;
      }

      setNotifications((previousNotifications) =>
        previousNotifications.map((notification) => ({
          ...notification,
          isRead: true,
        })),
      );

      onUnreadCountRefresh();
    } catch {
      if (isMounted.current) {
        setActionError(
          'Failed to mark all notifications as read. Please try again.',
        );
      }
    } finally {
      if (isMounted.current) {
        setIsSubmitting(false);
      }
    }
  }

  return (
    <section
      aria-label="Notifications"
      className="w-full overflow-hidden rounded-xl border border-(--border-strong) bg-(--surface) shadow-xl sm:w-96"
    >
      <div className="flex items-center justify-between gap-3 border-b border-(--border) px-4 py-4">
        <div>
          <h2 className="text-base font-medium text-(--text-primary)">
            Notifications
          </h2>

          <p
            aria-live="polite"
            className="mt-0.5 text-xs text-(--text-secondary)"
          >
            {unreadCount === 0
              ? 'No unread notifications'
              : `${unreadCount} unread`}
          </p>
        </div>

        <button
          type="button"
          onClick={handleMarkAllAsRead}
          disabled={
            isLoading || isSubmitting || unreadCount === 0 || Boolean(loadError)
          }
          className="inline-flex cursor-pointer items-center gap-1.5 rounded-md px-2 py-1.5 text-xs font-medium text-(--rating-text) transition-colors hover:bg-(--surface-hover) disabled:cursor-not-allowed disabled:opacity-50"
        >
          <CheckCheck className="h-4 w-4 shrink-0" strokeWidth={1.5} />
          Mark all as read
        </button>
      </div>

      {actionError && (
        <div role="alert" className="border-b border-(--border) px-4 py-3">
          <p className="text-xs text-red-500">{actionError}</p>
        </div>
      )}

      <div className="max-h-96 overflow-y-auto overscroll-contain p-2">
        {isLoading ? (
          <div className="flex items-center justify-center gap-2 px-4 py-10">
            <RefreshCw
              className="h-4 w-4 animate-spin text-(--text-secondary)"
              strokeWidth={1.5}
            />

            <p className="text-sm text-(--text-secondary)">
              Loading notifications...
            </p>
          </div>
        ) : loadError ? (
          <div className="flex flex-col items-center gap-3 px-4 py-8">
            <p
              role="alert"
              className="text-center text-sm text-(--text-secondary)"
            >
              {loadError}
            </p>

            <button
              type="button"
              onClick={handleRetry}
              className="inline-flex cursor-pointer items-center gap-2 rounded-lg border border-(--border-strong) px-3 py-2 text-xs font-medium text-(--text-primary) transition-colors hover:bg-(--surface-hover)"
            >
              <RefreshCw className="h-3.5 w-3.5" strokeWidth={1.5} />
              Try again
            </button>
          </div>
        ) : notifications.length === 0 ? (
          <div className="flex flex-col items-center px-4 py-10 text-center">
            <Bell
              className="h-9 w-9 text-(--text-tertiary)"
              strokeWidth={1.5}
            />

            <p className="mt-3 text-sm font-medium text-(--text-primary)">
              No notifications yet.
            </p>

            <p className="mt-1 text-xs text-(--text-secondary)">
              New likes and comments will appear here.
            </p>
          </div>
        ) : (
          <div className="space-y-1">
            {notifications.map((notification) => (
              <NotificationItem
                key={notification.id}
                notification={notification}
                onSelect={handleNotificationSelect}
                disabled={isSubmitting}
              />
            ))}
          </div>
        )}
      </div>
    </section>
  );
}
