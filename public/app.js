import { MEMBERS, STATUSES, normalizeTask, loadTasks, filterTasks, stats, demoTasks } from './board.js';

const key = 'cloud-sprint.tasks.v1';
const $ = id => document.getElementById(id);
let tasks = [];
let noticeTimer;
function notify(message) { $('notice').textContent = message; $('notice').hidden = false; clearTimeout(noticeTimer); noticeTimer = setTimeout(() => $('notice').hidden = true, 5500); }
try { tasks = loadTasks(localStorage.getItem(key)) ?? demoTasks(); }
catch { notify('Não foi possível ler os dados salvos. Um quadro vazio foi aberto para proteger seu backup.'); }

function persist(next) {
  try { localStorage.setItem(key, JSON.stringify(next)); tasks = next; render(); return true; }
  catch { notify('Não foi possível salvar. Libere espaço ou habilite o armazenamento do navegador.'); return false; }
}
function element(tag, text, className) { const e = document.createElement(tag); if (text !== undefined) e.textContent = text; if (className) e.className = className; return e; }
const labels = { todo: 'A fazer', doing: 'Em andamento', done: 'Concluída' };
function card(task) {
  const article = element('article', undefined, 'task-card');
  const top = element('div', undefined, 'task-top');
  top.append(element('span', { alta: 'Alta prioridade', media: 'Média prioridade', baixa: 'Baixa prioridade' }[task.priority], `priority ${task.priority}`));
  const edit = element('button', 'Editar', 'text-button'); edit.setAttribute('aria-label', `Editar ${task.title}`); edit.onclick = () => openForm(task); top.append(edit);
  const owner = element('div', undefined, 'task-owner');
  owner.append(element('span', task.owner.split(' ').map(n => n[0]).join(''), 'avatar'), element('span', task.owner));
  const actions = element('div', undefined, 'task-actions');
  const select = element('select'); select.setAttribute('aria-label', `Situação de ${task.title}`);
  for (const status of STATUSES) { const option = element('option', labels[status]); option.value = status; option.selected = status === task.status; select.append(option); }
  select.onchange = () => { if (!persist(tasks.map(t => t.id === task.id ? { ...t, status: select.value } : t))) select.value = task.status; };
  const remove = element('button', 'Excluir', 'text-button delete'); remove.setAttribute('aria-label', `Excluir ${task.title}`);
  remove.onclick = () => { if (confirm(`Excluir a tarefa "${task.title}"?`)) persist(tasks.filter(t => t.id !== task.id)); };
  actions.append(select, remove); article.append(top, element('h4', task.title), owner, actions); return article;
}
function render() {
  const summary = stats(tasks);
  for (const k of ['total', 'doing', 'done']) $(k).textContent = summary[k];
  $('percent').textContent = `${summary.percent}%`; $('progress').value = summary.percent;
  const visible = filterTasks(tasks, $('search').value, $('owner-filter').value);
  $('visible-count').textContent = `${visible.length} ${visible.length === 1 ? 'tarefa' : 'tarefas'}`;
  for (const status of STATUSES) {
    const list = $(status === 'todo' ? 'todo' : `${status}-list`);
    const items = visible.filter(t => t.status === status); list.replaceChildren(...items.map(card));
    $(`count-${status}`).textContent = items.length;
    if (!items.length) list.append(element('div', 'Nenhuma tarefa por aqui.', 'empty'));
  }
}
function openForm(task) {
  $('task-form').reset(); $('form-error').textContent = '';
  $('dialog-title').textContent = task ? 'Editar tarefa' : 'Nova tarefa';
  $('task-id').value = task?.id || ''; $('title').value = task?.title || '';
  $('owner').value = task?.owner || MEMBERS[0]; $('priority').value = task?.priority || 'media'; $('status').value = task?.status || 'todo';
  $('task-dialog').showModal(); $('title').focus();
}
$('new-task').onclick = () => openForm(); $('cancel').onclick = () => $('task-dialog').close();
$('task-form').onsubmit = event => {
  event.preventDefault();
  try {
    const task = normalizeTask({ id: $('task-id').value, title: $('title').value, owner: $('owner').value, priority: $('priority').value, status: $('status').value });
    if (!tasks.some(t => t.id === task.id) && tasks.length >= 500) throw new Error('O limite é de 500 tarefas. Exporte um backup e exclua tarefas antigas.');
    const next = tasks.some(t => t.id === task.id) ? tasks.map(t => t.id === task.id ? task : t) : [...tasks, task];
    if (persist(next)) { $('task-dialog').close(); notify('Tarefa salva.'); }
  } catch (err) { $('form-error').textContent = err.message; }
};
$('search').oninput = render; $('owner-filter').onchange = render;
$('export').onclick = () => {
  const url = URL.createObjectURL(new Blob([JSON.stringify(tasks, null, 2)], { type: 'application/json' }));
  const link = element('a'); link.href = url; link.download = 'cloud-sprint-backup.json'; link.click(); setTimeout(() => URL.revokeObjectURL(url), 1000);
  notify('Backup exportado em JSON.');
};
render();
fetch('/api/status').then(r => { if (!r.ok) throw new Error(); return r.json(); }).then(data => {
  $('server-status').textContent = `Servidor disponível · versão ${String(data.commit).slice(0, 7)}`;
  $('version').textContent = `v${data.version}`;
}).catch(() => $('server-status').textContent = 'Servidor indisponível. As tarefas continuam salvas neste navegador.');
