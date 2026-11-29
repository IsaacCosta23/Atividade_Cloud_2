export const MEMBERS = ['Isaac Costa', 'Helton Santos', 'Altamir Martins'];
export const STATUSES = ['todo', 'doing', 'done'];
export const PRIORITIES = ['alta', 'media', 'baixa'];

export function normalizeTask(input) {
  const title = String(input.title || '').trim();
  if (!title || title.length > 100) throw new Error('O título deve ter entre 1 e 100 caracteres.');
  if (!MEMBERS.includes(input.owner)) throw new Error('Selecione um integrante válido.');
  if (!STATUSES.includes(input.status)) throw new Error('Selecione uma situação válida.');
  if (!PRIORITIES.includes(input.priority)) throw new Error('Selecione uma prioridade válida.');
  return { id: String(input.id || crypto.randomUUID()), title, owner: input.owner, status: input.status, priority: input.priority };
}

export function loadTasks(raw) {
  if (raw === null) return null;
  const parsed = JSON.parse(raw);
  if (!Array.isArray(parsed) || parsed.length > 500) throw new Error('Dados de tarefas inválidos.');
  const tasks = parsed.map(normalizeTask);
  if (new Set(tasks.map(t => t.id)).size !== tasks.length) throw new Error('Identificadores duplicados.');
  return tasks;
}

export function filterTasks(tasks, query = '', owner = '') {
  const term = query.trim().toLocaleLowerCase('pt-BR');
  return tasks.filter(t => (!owner || t.owner === owner) && t.title.toLocaleLowerCase('pt-BR').includes(term));
}

export function stats(tasks) {
  const total = tasks.length;
  const done = tasks.filter(t => t.status === 'done').length;
  return { total, done, doing: tasks.filter(t => t.status === 'doing').length, percent: total ? Math.round(done / total * 100) : 0 };
}

export function demoTasks() {
  return [
    ['Definir as funcionalidades do projeto', 'Isaac Costa', 'done', 'alta'],
    ['Desenhar a interface do quadro', 'Helton Santos', 'doing', 'media'],
    ['Planejar os testes automatizados', 'Altamir Martins', 'todo', 'alta'],
    ['Revisar a documentação em equipe', 'Isaac Costa', 'todo', 'media'],
    ['Ensaiar a demonstração em sala', 'Helton Santos', 'todo', 'baixa'],
  ].map(([title, owner, status, priority]) => normalizeTask({ title, owner, status, priority }));
}
