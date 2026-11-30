import { test } from 'node:test';
import assert from 'node:assert/strict';
import { sanitizeRoomCode, resolveBootIntent } from '../../src/QuizGame.Server/wwwroot/js/joinState.js';

test('sanitizeRoomCode extracts at most six digits', () => {
  assert.equal(sanitizeRoomCode('123456'), '123456');
  assert.equal(sanitizeRoomCode(' 12-34 5678 '), '123456');
  assert.equal(sanitizeRoomCode('abc98x76'), '9876');
  assert.equal(sanitizeRoomCode(null), '');
  assert.equal(sanitizeRoomCode(undefined), '');
});

test('resolveBootIntent prefills QR code without rejoining when no session is stored', () => {
  assert.deepEqual(
    resolveBootIntent('?code=123456', null),
    { prefillCode: '123456', shouldRejoin: false },
  );
});

test('resolveBootIntent allows rejoin when QR code matches stored session room', () => {
  const stored = { token: 'jwt-1', roomCode: '123456' };
  assert.deepEqual(
    resolveBootIntent('?code=123456', stored),
    { prefillCode: '123456', shouldRejoin: true },
  );
});

test('resolveBootIntent skips stored session rejoin when QR code targets a different room', () => {
  const stored = { token: 'jwt-1', roomCode: '111111' };
  assert.deepEqual(
    resolveBootIntent('?code=222222', stored),
    { prefillCode: '222222', shouldRejoin: false },
  );
});

test('resolveBootIntent rejoins stored session when URL has no or non-digit code', () => {
  const stored = { token: 'jwt-1', roomCode: '111111' };
  assert.deepEqual(
    resolveBootIntent('', stored),
    { prefillCode: '', shouldRejoin: true },
  );
  assert.deepEqual(
    resolveBootIntent('?code=abc', stored),
    { prefillCode: '', shouldRejoin: true },
  );
});
