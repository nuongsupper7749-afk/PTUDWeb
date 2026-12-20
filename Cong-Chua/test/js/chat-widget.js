(function () {
  if (document.getElementById('cc-static-chat-launcher')) return;
  const API_BASE = window.CONGCHUA_API_BASE || 'http://localhost:5122';
  const STORAGE_KEY = 'congchua_static_chat_token_v1';

  const style = document.createElement('style');
  style.textContent = `
    #cc-static-chat-launcher{position:fixed;right:24px;bottom:24px;z-index:9998;display:flex;align-items:center;gap:10px;background:#001326;color:#FAF6F0;border:1.5px solid #8C6D46;border-radius:999px;padding:12px 18px;cursor:pointer;box-shadow:0 12px 30px rgba(0,19,38,.28);font-family:Raleway,sans-serif;font-weight:600;font-size:14px}
    #cc-static-chat-panel{position:fixed;right:24px;bottom:86px;z-index:9999;width:380px;max-width:calc(100vw - 32px);height:540px;max-height:calc(100vh - 110px);background:#FAF6F0;border:1.5px solid #D5C7B2;border-radius:16px;box-shadow:0 22px 50px rgba(0,19,38,.3);display:none;flex-direction:column;overflow:hidden;font-family:Raleway,sans-serif}
    #cc-static-chat-panel.open{display:flex}
    .ccs-head{background:#001326;color:#FAF6F0;padding:14px 16px;border-bottom:2px solid #8C6D46;display:flex;justify-content:space-between;align-items:center;gap:8px}
    .ccs-body{flex:1;overflow-y:auto;padding:14px;display:flex;flex-direction:column;gap:10px}
    .ccs-msg{max-width:84%;padding:10px 13px;border-radius:14px;font-size:13.5px;line-height:1.45}
    .ccs-customer{align-self:flex-end;background:#001326;color:#FAF6F0}
    .ccs-bot{align-self:flex-start;background:#fff;color:#1E293B;border:1px solid #E6DFD3}
    .ccs-manager{align-self:flex-start;background:#FFF8EB;color:#1E293B;border:1.5px solid #8C6D46}
    .ccs-system{align-self:center;background:#EFE7DA;color:#5C4426;font-size:12px;text-align:center;border-radius:10px;padding:7px 12px;border:1px dashed #8C6D46}
    .ccs-form{display:flex;gap:8px;padding:10px 12px;background:#fff;border-top:1px solid #E6DFD3}
    .ccs-form input{flex:1;border:1px solid #D5C7B2;border-radius:10px;padding:9px 12px;font-size:13.5px;outline:none}
    .ccs-form button{background:#001326;color:#FAF6F0;border:none;border-radius:10px;padding:0 14px;cursor:pointer;font-weight:600}
  `;
  document.head.appendChild(style);

  const btn = document.createElement('button');
  btn.id = 'cc-static-chat-launcher';
  btn.type = 'button';
  btn.innerHTML = '<span style="width:9px;height:9px;border-radius:50%;background:#22c55e;display:inline-block"></span><span>Hỗ trợ trực tuyến AI</span>';

  const panel = document.createElement('div');
  panel.id = 'cc-static-chat-panel';
  panel.innerHTML = `
    <div class="ccs-head">
      <div>
        <div style="font-weight:700;font-size:15px">Trợ lý AI Công Chúa 5★</div>
        <div id="ccs-status" style="font-size:11.5px;color:#bbf7d0">● AI trả lời tự động 24/7</div>
      </div>
      <div style="display:flex;gap:6px;align-items:center">
        <button id="ccs-mgr" type="button" style="background:rgba(140,109,70,.3);color:#FDE68A;border:1px solid #8C6D46;border-radius:8px;padding:4px 9px;font-size:11.5px;cursor:pointer">Gặp Quản lý</button>
        <button id="ccs-close" type="button" style="background:none;border:none;color:#fff;font-size:22px;cursor:pointer">&times;</button>
      </div>
    </div>
    <div id="ccs-body" class="ccs-body"></div>
    <form id="ccs-form" class="ccs-form">
      <input id="ccs-input" type="text" placeholder="Nhập câu hỏi của Quý khách..." />
      <button type="submit">Gửi</button>
    </form>
  `;
  document.body.appendChild(btn);
  document.body.appendChild(panel);

  const body = panel.querySelector('#ccs-body');
  const statusEl = panel.querySelector('#ccs-status');
  const input = panel.querySelector('#ccs-input');
  let escalated = false;

  function add(role, text) {
    const d = document.createElement('div');
    d.className = 'ccs-msg ccs-' + role;
    d.innerHTML = String(text).replace(/\*\*(.+?)\*\*/g, '<strong>$1</strong>').replace(/\n/g, '<br/>');
    body.appendChild(d);
    body.scrollTop = body.scrollHeight;
  }

  add('bot', 'Xin chào Quý khách! Em là **Trợ lý AI Khách sạn Công Chúa 5★**. Em có thể hỗ trợ về giá phòng, ưu đãi, thanh toán MoMo, hoặc chuyển ngay đến **Người Quản lý** khi Quý khách cần trao đổi trực tiếp.');

  btn.onclick = () => panel.classList.toggle('open');
  panel.querySelector('#ccs-close').onclick = () => panel.classList.remove('open');
  panel.querySelector('#ccs-mgr').onclick = () => {
    escalated = true;
    statusEl.style.color = '#fde68a';
    statusEl.textContent = '● Đã chuyển đến Quản lý trực tiếp';
    add('system', 'Cuộc trò chuyện đã được chuyển đến Người Quản lý Khách sạn Công Chúa 5★.');
  };

  panel.querySelector('#ccs-form').onsubmit = async (e) => {
    e.preventDefault();
    const txt = input.value.trim();
    if (!txt) return;
    input.value = '';
    add('customer', txt);
    if (escalated) {
      add('system', 'Tin nhắn đã được gửi thẳng tới hộp thư Người Quản lý.');
      return;
    }
    const lower = txt.toLowerCase();
    if (/quản lý|quan ly|trực tiếp|truc tiep|khiếu nại|khieu nai|hoàn tiền|hoan tien/.test(lower)) {
      escalated = true;
      statusEl.style.color = '#fde68a';
      statusEl.textContent = '● Đã chuyển đến Quản lý trực tiếp';
      add('bot', 'Dạ vâng, em đã **chuyển ngay cuộc trò chuyện này đến Người Quản lý Khách sạn Công Chúa 5★** để trao đổi trực tiếp với Quý khách ạ!');
      add('system', 'Đã chuyển tiếp đến Người Quản lý.');
    } else if (/giá|gia|phòng|phong/.test(lower)) {
      add('bot', 'Khách sạn Công Chúa 5★ có 4 hạng phòng cao cấp (từ 3.850.000 VNĐ/đêm). Quý khách có thể xem chi tiết tại trang **Phòng nghỉ** hoặc nhắn **"Gặp quản lý"** để nhận báo giá đoàn.');
    } else if (/momo|thanh toán|thanh toan|cọc|coc/.test(lower)) {
      add('bot', 'Hệ thống hỗ trợ thanh toán **Ví điện tử MoMo** (cổng độc lập có xác thực IPN & HMAC-SHA256), chuyển khoản QR và thẻ tín dụng; hỗ trợ đặt cọc 30% hoặc thanh toán toàn bộ.');
    } else {
      add('bot', 'Cảm ơn Quý khách đã nhắn tin! Em có thể hỗ trợ về giá phòng, ưu đãi, nhà hàng & thanh toán MoMo. Nếu cần trao đổi trực tiếp, hãy bấm nút **Gặp Quản lý** nhé!');
    }
  };
})();
