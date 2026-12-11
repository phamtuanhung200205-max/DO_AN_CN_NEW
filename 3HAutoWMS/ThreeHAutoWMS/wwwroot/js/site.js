function toggleMobileSidebar() {
  const sidebar = document.getElementById('appSidebar');
  const overlay = document.getElementById('sidebarOverlay');
  if (sidebar) sidebar.classList.toggle('-translate-x-full');
  if (overlay) overlay.classList.toggle('hidden');
}

function openTransactionModal(type, preselectedProductId, suggestedQty, suggestedPartner, suggestedNote) {
  const modal = document.getElementById('transactionModal');
  if (!modal) return;

  const header = document.getElementById('txModalHeader');
  const icon = document.getElementById('txModalIcon');
  const title = document.getElementById('txModalTitle');
  const partnerLabel = document.getElementById('txPartnerLabel');
  const partnerInput = document.getElementById('txPartner');
  const qtyInput = document.getElementById('txQuantity');
  const noteInput = document.getElementById('txNote');
  const submitBtn = document.getElementById('txSubmitBtn');
  const typeInput = document.getElementById('txType');
  const selectEl = document.getElementById('txProductId');
  const form = document.getElementById('transactionForm');

  if (form) form.reset();
  if (typeInput) typeInput.value = type || 'IN';

  if (preselectedProductId && selectEl) {
    selectEl.value = preselectedProductId;
  }
  if (suggestedQty && qtyInput) {
    qtyInput.value = suggestedQty;
  }
  if (suggestedPartner && partnerInput) {
    partnerInput.value = suggestedPartner;
  }
  if (suggestedNote && noteInput) {
    noteInput.value = suggestedNote;
  }

  if (type === 'OUT') {
    header.className = 'bg-amber-600 p-5 text-white flex items-center justify-between';
    icon.className = 'fa-solid fa-arrow-up-long';
    title.textContent = 'Lập Phiếu Xuất Kho (- Trừ tồn)';
    partnerLabel.innerHTML = 'Bộ phận nhận / Xưởng Gara / Khách hàng <span class="text-red-500">*</span>';
    partnerInput.placeholder = 'VD: Xưởng dịch vụ Gara 3H - Cầu nâng số 2';
    submitBtn.className = 'px-5 py-2.5 rounded-lg bg-amber-600 hover:bg-amber-700 text-white text-xs font-bold uppercase shadow-md flex items-center gap-2 transition';
    submitBtn.innerHTML = '<i class="fa-solid fa-check"></i> Xác Nhận Xuất Kho';
  } else {
    header.className = 'bg-emerald-600 p-5 text-white flex items-center justify-between';
    icon.className = 'fa-solid fa-arrow-down-long';
    title.textContent = 'Lập Phiếu Nhập Kho (+ Cộng tồn)';
    partnerLabel.innerHTML = 'Nhà cung cấp / Nguồn nhập <span class="text-red-500">*</span>';
    partnerInput.placeholder = 'VD: Nhà phân phối KYB Việt Nam';
    submitBtn.className = 'px-5 py-2.5 rounded-lg bg-emerald-600 hover:bg-emerald-700 text-white text-xs font-bold uppercase shadow-md flex items-center gap-2 transition';
    submitBtn.innerHTML = '<i class="fa-solid fa-check"></i> Xác Nhận Nhập Kho';
  }

  modal.classList.remove('hidden');
  modal.classList.add('flex');
}

function closeTransactionModal() {
  const modal = document.getElementById('transactionModal');
  if (!modal) return;
  modal.classList.add('hidden');
  modal.classList.remove('flex');
}

function dismissToast() {
  const toast = document.getElementById('toastNotification');
  if (toast) {
    toast.classList.add('hidden');
    toast.classList.remove('flex');
  }
}

document.addEventListener('DOMContentLoaded', function () {
  const toast = document.getElementById('toastNotification');
  if (toast && !toast.classList.contains('hidden')) {
    setTimeout(dismissToast, 3800);
  }
  loadFloatingAiBadge();
});

// ================= FLOATING AI CHAT WIDGET =================
function escapeAndFormatAi(text) {
  const escaped = (text || '')
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;');
  return escaped
    .replace(/\*\*(.+?)\*\*/g, '<strong class="text-slate-900">$1</strong>')
    .replace(/`(.+?)`/g, '<code class="font-mono bg-slate-100 text-brand-primary px-1 py-0.5 rounded text-[10px]">$1</code>')
    .replace(/\*(.+?)\*/g, '<em>$1</em>')
    .replace(/\n/g, '<br>');
}

async function loadFloatingAiBadge() {
  const dot = document.getElementById('floatingAiAlertDot');
  const healthLine = document.getElementById('floatingAiHealthLine');
  if (!dot && !healthLine) return;

  try {
    const resp = await fetch('/AiAssistant/QuickSummary');
    if (!resp.ok) return;
    const data = await resp.json();
    const totalAlerts = (data.criticalCount || 0) + (data.warningCount || 0);
    if (dot && totalAlerts > 0) {
      dot.textContent = totalAlerts;
      dot.classList.remove('hidden');
      dot.classList.add('flex');
    }
    if (healthLine) {
      healthLine.textContent = `Sức khỏe kho: ${data.healthScore}/100 • ${totalAlerts} cảnh báo`;
    }
  } catch (e) {}
}

function toggleFloatingAi() {
  const panel = document.getElementById('floatingAiPanel');
  if (!panel) return;
  const isHidden = panel.classList.contains('hidden');
  if (isHidden) {
    panel.classList.remove('hidden');
    panel.classList.add('flex');
    const input = document.getElementById('floatingAiInput');
    if (input) setTimeout(() => input.focus(), 80);
  } else {
    panel.classList.add('hidden');
    panel.classList.remove('flex');
  }
}

function appendFloatingAiMessage(role, htmlContent, meta) {
  const box = document.getElementById('floatingAiMessages');
  if (!box) return null;

  const wrap = document.createElement('div');
  if (role === 'user') {
    wrap.className = 'flex justify-end';
    wrap.innerHTML = `<div class="bg-brand-primary text-white rounded-xl rounded-tr-none px-3 py-2 shadow-xs max-w-[85%] leading-relaxed">${htmlContent}</div>`;
  } else {
    wrap.className = 'flex items-start gap-2';
    wrap.innerHTML = `
      <div class="w-7 h-7 rounded-lg bg-brand-navy text-sky-400 flex items-center justify-center shrink-0 text-[11px]">
        <i class="fa-solid fa-robot"></i>
      </div>
      <div class="bg-white border border-slate-200 rounded-xl rounded-tl-none p-2.5 shadow-xs max-w-[86%] space-y-1">
        ${meta ? `<div class="text-[10px] font-bold text-brand-primary">${meta}</div>` : ''}
        <div class="text-slate-700 leading-relaxed">${htmlContent}</div>
      </div>
    `;
  }
  box.appendChild(wrap);
  box.scrollTop = box.scrollHeight;
  return wrap;
}

async function sendFloatingAiPrompt(text) {
  const panel = document.getElementById('floatingAiPanel');
  if (panel && panel.classList.contains('hidden')) {
    toggleFloatingAi();
  }
  await submitFloatingAiQuestion(text);
}

async function handleFloatingAiSubmit(e) {
  e.preventDefault();
  const input = document.getElementById('floatingAiInput');
  const text = (input?.value || '').trim();
  if (!text) return;
  await submitFloatingAiQuestion(text);
}

const floatingAiHistory = [];

async function submitFloatingAiQuestion(text) {
  const input = document.getElementById('floatingAiInput');
  const btn = document.getElementById('floatingAiSendBtn');
  const token = document.querySelector('#floatingAiForm input[name="__RequestVerificationToken"]')?.value || '';

  if (input) input.value = '';
  appendFloatingAiMessage('user', escapeAndFormatAi(text));
  const loading = appendFloatingAiMessage('ai', '<span class="text-slate-400"><i class="fa-solid fa-spinner fa-spin mr-1"></i> Đang phân tích...</span>');
  if (btn) btn.disabled = true;

  try {
    const resp = await fetch('/AiAssistant/Ask', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'RequestVerificationToken': token
      },
      body: JSON.stringify({ message: text, history: floatingAiHistory })
    });
    const data = await resp.json();
    if (loading) loading.remove();
    appendFloatingAiMessage('ai', escapeAndFormatAi(data.reply), `${data.source} • ${data.timestamp}`);
    floatingAiHistory.push({ role: 'user', text });
    floatingAiHistory.push({ role: 'model', text: data.reply || '' });
    if (floatingAiHistory.length > 10) floatingAiHistory.splice(0, 2);
  } catch (err) {
    if (loading) loading.remove();
    appendFloatingAiMessage('ai', '<span class="text-red-600">Không thể kết nối tới Trợ lý AI.</span>');
  } finally {
    if (btn) btn.disabled = false;
    if (input) input.focus();
  }
}
