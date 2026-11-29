import { test } from 'node:test';
import assert from 'node:assert/strict';
import { createServer } from '../server.js';

// Injeta requisições no handler real do servidor sem abrir portas locais.
// O smoke test Docker do CI cobre a comunicação HTTP pela rede.
const server = createServer({ commit: 'test-commit' });
const base = 'http://unit.test';
function fetch(url, options = {}) {
  return new Promise((resolve, reject) => {
    const headers = new Headers();
    const res = {
      statusCode: 200,
      setHeader(name, value) { headers.set(name, value); },
      writeHead(status, extra = {}) { this.statusCode = status; for (const [name, value] of Object.entries(extra)) headers.set(name, value); return this; },
      end(body) { resolve(new Response(body ?? null, { status: this.statusCode, headers })); },
    };
    Promise.resolve(server.listeners('request')[0]({ url: new URL(url).pathname + new URL(url).search, method: options.method || 'GET' }, res)).catch(reject);
  });
}

test('página inicial entrega a aplicação em português', async () => {
  const response = await fetch(base); assert.equal(response.status, 200);
  assert.match(response.headers.get('content-type'), /text\/html/);
  assert.match(await response.text(), /Cloud Sprint/);
});
test('health check informa versão e commit', async () => {
  const response = await fetch(`${base}/health`); const data = await response.json();
  assert.equal(data.status, 'ok'); assert.equal(data.commit, 'test-commit'); assert.equal(data.version, '1.0.0');
});
test('API de status não usa cache', async () => {
  const response = await fetch(`${base}/api/status`); assert.equal(response.headers.get('cache-control'), 'no-store');
  assert.equal((await response.json()).app, 'Cloud Sprint');
});
test('arquivos públicos têm o MIME correto', async () => {
  for (const [file, mime] of [['styles.css', 'text/css'], ['app.js', 'text/javascript'], ['board.js', 'text/javascript'], ['favicon.svg', 'image/svg+xml']]) {
    const response = await fetch(`${base}/${file}`); assert.equal(response.status, 200); assert.ok(response.headers.get('content-type').startsWith(mime));
  }
});
test('arquivos do projeto e rotas desconhecidas ficam inacessíveis', async () => {
  for (const file of ['package.json', 'server.js', '.env', '.git/config', 'unknown', '%2e%2e/server.js']) assert.equal((await fetch(`${base}/${file}`)).status, 404);
});
test('métodos de escrita são bloqueados', async () => {
  const response = await fetch(base, { method: 'POST', body: 'test' }); assert.equal(response.status, 405); assert.equal(response.headers.get('allow'), 'GET, HEAD');
});
test('HEAD retorna cabeçalhos sem conteúdo', async () => {
  const response = await fetch(base, { method: 'HEAD' }); assert.equal(response.status, 200); assert.equal(await response.text(), '');
});
test('respostas incluem proteção de conteúdo e frames', async () => {
  const response = await fetch(base); assert.equal(response.headers.get('x-content-type-options'), 'nosniff'); assert.equal(response.headers.get('x-frame-options'), 'DENY'); assert.match(response.headers.get('content-security-policy'), /script-src 'self'/);
});
