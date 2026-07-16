import { createServer } from 'http';
import app from './server/server.mjs'; // your Angular SSR server entry

const port = process.env.PORT || 4000;
console.log('SSR SERVER STARTING...');
console.log('CWD:', process.cwd());
console.log('Node version:', process.version);

app().then((server) => {
  server.listen(port, () => {
    console.log(`✅ Listening on port ${port}`);
  });
});