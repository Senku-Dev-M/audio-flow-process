# Audio Processing Client

## Frontend architecture

The app is organized by *features* to keep the audio domain isolated and easy to scale.

```
src/
  features/
    audio/
      components/   UI for uploading and listing audios
      hooks/        state logic (upload, errors, refresh)
      api/          HTTP calls to the backend
      types.ts      typed contracts (no any)
      index.ts      public exports for the feature
  shared/
    components/     reusable components
    styles/         global styles and palette
  App.tsx           main layout and composition
  main.tsx          React entrypoint
```

### Data flow

1. `useAudioUpload` manages selection, upload, errors, and audio list state.
2. `audioApi` centralizes backend calls (`POST /api/audio/upload`, `GET /api/audio?userId=...`).
3. `UploadForm` triggers the upload and `AudioList` renders the user list.

### Practices applied

- Dedicated types and interfaces in `types.ts`.
- Clear separation of UI, hooks, and API layer.
- UI with a defined palette, visible states, and smooth animations.

## Backend configuration

For development, Vite proxies `https://localhost:7202` for all `/api` routes.
If you want to point to another environment, define:

```
VITE_API_BASE_URL=https://localhost:7202/api
```

## Scripts

```
npm run dev
npm run build
npm run preview
```
