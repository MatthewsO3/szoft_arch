/** Sanitizes a room code input to at most 6 digits. */
export function sanitizeRoomCode(value) {
  return String(value ?? '').replace(/\D/g, '').slice(0, 6);
}

/**
 * Resolves the initial prefill code and whether boot() should attempt to rejoin
 * an existing stored session, ensuring deep links for a new room (?code=...)
 * are never hijacked by an older stored session.
 */
export function resolveBootIntent(search, storedSession) {
  const params = new URLSearchParams(search || '');
  const prefillCode = sanitizeRoomCode(params.get('code'));
  const hasStored = Boolean(storedSession?.token && storedSession?.roomCode);
  const shouldRejoin = hasStored && (!prefillCode || prefillCode === storedSession.roomCode);
  return { prefillCode, shouldRejoin };
}
