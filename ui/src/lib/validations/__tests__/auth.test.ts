import { describe, it, expect } from 'vitest';
import {
  loginSchema,
  passwordPolicy,
  changePasswordSchema,
  createUserPasswordPolicy,
  resetPasswordSchema,
} from '../auth';

describe('passwordPolicy', () => {
  // ── Happy path ───────────────────────────────────────────────────────────

  it('accepts a valid password meeting all rules', () => {
    const result = passwordPolicy.safeParse('Password123!');
    expect(result.success).toBe(true);
  });

  it('accepts a complex password with multiple special chars', () => {
    const result = passwordPolicy.safeParse('C0mpl3x!@#Pass');
    expect(result.success).toBe(true);
  });

  // ── Uppercase violations ─────────────────────────────────────────────────

  it('rejects password without uppercase letter', () => {
    const result = passwordPolicy.safeParse('password123!');
    expect(result.success).toBe(false);
    if (!result.success) {
      expect(result.error.issues[0].message).toContain('mayúscula');
    }
  });

  // ── Lowercase violations ─────────────────────────────────────────────────

  it('rejects password without lowercase letter', () => {
    const result = passwordPolicy.safeParse('PASSWORD123!');
    expect(result.success).toBe(false);
    if (!result.success) {
      expect(result.error.issues[0].message).toContain('minúscula');
    }
  });

  // ── Digit violations ─────────────────────────────────────────────────────

  it('rejects password without digit', () => {
    const result = passwordPolicy.safeParse('Password!!!');
    expect(result.success).toBe(false);
    if (!result.success) {
      expect(result.error.issues[0].message).toContain('dígito');
    }
  });

  // ── Special character violations ─────────────────────────────────────────

  it('rejects password without special character', () => {
    const result = passwordPolicy.safeParse('Password123');
    expect(result.success).toBe(false);
    if (!result.success) {
      expect(result.error.issues[0].message).toContain('especial');
    }
  });

  // ── Minimum length violations ────────────────────────────────────────────

  it('rejects short password (< 8 chars)', () => {
    const result = passwordPolicy.safeParse('Pa1!');
    expect(result.success).toBe(false);
    if (!result.success) {
      const hasMinLengthError = result.error.issues.some((issue) =>
        issue.message.includes('8 caracteres'),
      );
      expect(hasMinLengthError).toBe(true);
    }
  });

  // ── Triangulation: empty string ──────────────────────────────────────────

  it('rejects empty string', () => {
    const result = passwordPolicy.safeParse('');
    expect(result.success).toBe(false);
  });
});

describe('loginSchema', () => {
  it('accepts an email or usucod identifier', () => {
    expect(loginSchema.safeParse({ identifier: 'jperez', password: 'Password123!' }).success).toBe(true);
    expect(loginSchema.safeParse({ identifier: 'jperez@docflow.cl', password: 'Password123!' }).success).toBe(true);
  });
});

describe('createUserPasswordPolicy', () => {
  it('is an alias for passwordPolicy', () => {
    // Both should accept the same valid password
    const validResult = createUserPasswordPolicy.safeParse('Password123!');
    expect(validResult.success).toBe(true);

    // Both should reject a weak password
    const invalidResult = createUserPasswordPolicy.safeParse('weak');
    expect(invalidResult.success).toBe(false);
  });
});

describe('changePasswordSchema', () => {
  it('accepts valid change password payload', () => {
    const result = changePasswordSchema.safeParse({
      currentPassword: 'OldPass1!',
      newPassword: 'NewStrongPass1!',
      confirmPassword: 'NewStrongPass1!',
    });
    expect(result.success).toBe(true);
  });

  it('rejects when newPassword does not match confirmPassword', () => {
    const result = changePasswordSchema.safeParse({
      currentPassword: 'OldPass1!',
      newPassword: 'NewStrongPass1!',
      confirmPassword: 'DifferentPass1!',
    });
    expect(result.success).toBe(false);
    if (!result.success) {
      const mismatchError = result.error.issues.find(
        (issue) => issue.path[0] === 'confirmPassword',
      );
      expect(mismatchError?.message).toContain('coinciden');
    }
  });

  it('rejects when newPassword fails password policy', () => {
    const result = changePasswordSchema.safeParse({
      currentPassword: 'OldPass1!',
      newPassword: 'weak',
      confirmPassword: 'weak',
    });
    expect(result.success).toBe(false);
  });
});

describe('resetPasswordSchema', () => {
  it('accepts valid reset password payload', () => {
    const result = resetPasswordSchema.safeParse({
      newPassword: 'NewStrongPass1!',
      confirmPassword: 'NewStrongPass1!',
    });
    expect(result.success).toBe(true);
  });

  it('rejects when passwords do not match', () => {
    const result = resetPasswordSchema.safeParse({
      newPassword: 'NewStrongPass1!',
      confirmPassword: 'Mismatch1!',
    });
    expect(result.success).toBe(false);
  });
});
