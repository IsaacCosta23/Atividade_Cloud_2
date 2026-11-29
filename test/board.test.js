import { test } from 'node:test';
import assert from 'node:assert/strict';
import { normalizeTask, loadTasks, filterTasks, stats, demoTasks } from '../public/board.js';
const task = { title: 'Testar pipeline', owner: 'Isaac Costa', status: 'todo', priority: 'alta' };

test('criação atribui identificador e remove espaços do título', () => { const t = normalizeTask({ ...task, title: '  Testar pipeline  ' }); assert.ok(t.id); assert.equal(t.title, 'Testar pipeline'); });
test('título vazio ou longo é rejeitado', () => { for (const title of ['', ' ', 'a'.repeat(101)]) assert.throws(() => normalizeTask({ ...task, title })); });
test('responsável, situação e prioridade inválidos são rejeitados', () => { for (const field of ['owner', 'status', 'priority']) assert.throws(() => normalizeTask({ ...task, [field]: 'inválido' })); });
test('backup válido pode ser lido e preservar identificadores', () => { const tasks = demoTasks(); assert.deepEqual(loadTasks(JSON.stringify(tasks)), tasks); assert.equal(loadTasks(null), null); assert.deepEqual(loadTasks('[]'), []); });
test('backup corrompido ou duplicado é rejeitado', () => { for (const raw of ['{', '{}', '[{}]', JSON.stringify([{ ...task, id: '1' }, { ...task, id: '1' }])]) assert.throws(() => loadTasks(raw)); });
test('busca combina texto e responsável', () => { const tasks = demoTasks(); assert.equal(filterTasks(tasks, ' DOCUMENTAÇÃO ', 'Isaac Costa').length, 1); assert.equal(filterTasks(tasks, 'documentação', 'Helton Santos').length, 0); });
test('contagem e progresso refletem situações', () => { assert.deepEqual(stats(demoTasks()), { total: 5, done: 1, doing: 1, percent: 20 }); assert.deepEqual(stats([]), { total: 0, done: 0, doing: 0, percent: 0 }); });
test('alterações e exclusões recalculam o progresso', () => { const original = demoTasks(); const changed = original.map(t => ({ ...t, status: 'done' })); assert.equal(stats(changed).percent, 100); assert.equal(stats(changed.slice(1)).total, 4); assert.equal(stats(original).percent, 20); });
