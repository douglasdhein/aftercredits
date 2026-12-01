
import type {
  Notification,
  UnreadNotificationsCountResponse,
} from '../types/notification';

const API_URL = import.meta.env.VITE_API_URL;

async function getErrorMessage(
  response: Response,
  fallbackMessage: string,
): Promise<string> {
  try {
    const data = await response.json();

    return data.message || fallbackMessage;
  } catch {
    return fallbackMessage;
  }
}

export async function getNotifications(
  token: string,
): Promise<Notification[]> {
  const response = await fetch(`${API_URL}/notifications`, {
    headers: {
      Authorization: `Bearer ${token}`,
    },
  });

  if (!response.ok) {
    throw new Error(
      await getErrorMessage(
        response,
        'Failed to load notifications.',
      ),
    );
  }

  return response.json();
}

export async function getUnreadNotificationsCount(
  token: string,
): Promise<UnreadNotificationsCountResponse> {
  const response = await fetch(
    `${API_URL}/notifications/unread-count`,
    {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    },
  );

  if (!response.ok) {
    throw new Error(
      await getErrorMessage(
        response,
        'Failed to load unread notifications count.',
      ),
    );
  }

  return response.json();
}

export async function markNotificationAsRead(
  notificationId: number,
  token: string,
): Promise<void> {
  const response = await fetch(
    `${API_URL}/notifications/${notificationId}/read`,
    {
      method: 'PATCH',
      headers: {
        Authorization: `Bearer ${token}`,
      },
    },
  );

  if (!response.ok) {
    throw new Error(
      await getErrorMessage(
        response,
        'Failed to mark notification as read.',
      ),
    );
  }
}

export async function markAllNotificationsAsRead(
  token: string,
): Promise<void> {
  const response = await fetch(
    `${API_URL}/notifications/read-all`,
    {
      method: 'PATCH',
      headers: {
        Authorization: `Bearer ${token}`,
      },
    },
  );

  if (!response.ok) {
    throw new Error(
      await getErrorMessage(
        response,
        'Failed to mark all notifications as read.',
      ),
    );
  }
}
