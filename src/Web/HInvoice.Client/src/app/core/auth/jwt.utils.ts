export interface JwtPayload {
  sub: string;
  email: string;
  name?: string;
  jti?: string;
  exp: number;
  iss?: string;
  aud?: string;

  role?: string | string[];
  permission?: string | string[];

  security_stamp?: string;

  [key: string]: unknown;
}

export function decodeJwt(token: string): JwtPayload {
  try {
    const base64Payload = token.split('.')[1];
    const jsonPayload = atob(base64Payload);
    return JSON.parse(jsonPayload) as JwtPayload;
  } catch {
    throw new Error('Invalid JWT token');
  }
}

export function getTokenExpiration(token: string): number {
  const payload = decodeJwt(token);
  return payload.exp * 1000;
}

export function isTokenExpired(
  token: string,
  bufferSeconds = 0
): boolean {
  const exp = getTokenExpiration(token);
  const now = Date.now();

  return now >= exp - bufferSeconds * 1000;
}

export function normalizeClaim(
  claim?: string | string[]
): string[] {
  if (!claim) return [];
  return Array.isArray(claim) ? claim : [claim];
}
