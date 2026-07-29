// Stops the app started by global-setup. Kills by port rather than by pid: the recorded pid is the
// `dotnet` launcher, which is not always the process that ends up holding the socket.
import { stopApp } from './app.mjs';
import { readRunState } from './env.mjs';

export default async function globalTeardown() {
  const state = readRunState();
  stopApp();
  console.log(`[qa] stopped app${state?.base ? ` at ${state.base}` : ''}`);
}
