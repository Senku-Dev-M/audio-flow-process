import { createContext, useContext, useEffect, useMemo, useState } from 'react';
import type { ReactNode } from 'react';

interface UserContextValue {
  userId: string;
  setUserId: (value: string) => void;
}

const STORAGE_KEY = 'audio-processing-user-id';

const UserContext = createContext<UserContextValue | undefined>(undefined);

export const UserProvider = ({ children }: { children: ReactNode }) => {
  const [userId, setUserId] = useState(() => {
    const stored = localStorage.getItem(STORAGE_KEY);
    return stored ?? 'demo-user';
  });

  useEffect(() => {
    localStorage.setItem(STORAGE_KEY, userId);
  }, [userId]);

  const value = useMemo(() => ({ userId, setUserId }), [userId]);

  return <UserContext.Provider value={value}>{children}</UserContext.Provider>;
};

export const useUser = (): UserContextValue => {
  const context = useContext(UserContext);
  if (!context) {
    throw new Error('useUser must be used within UserProvider');
  }
  return context;
};
