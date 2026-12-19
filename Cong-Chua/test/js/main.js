/**
 * Shared Interactive Scripts - Công Chúa
 */

// Room Details: Switch main photo from thumbnail button
function setMainRoomPhoto(btn) {
  const mainPhoto = document.getElementById('main-room-photo');
  const thumbImg = btn ? btn.querySelector('img') : null;
  if (mainPhoto && thumbImg) {
    mainPhoto.src = thumbImg.src;
    mainPhoto.alt = thumbImg.alt || mainPhoto.alt;
  }
}

// Reviews Page: Filter reviews by star rating
function filterStars() {
  const starFilter = document.getElementById('star-filter');
  if (!starFilter) return;
  const s = starFilter.value;
  document.querySelectorAll('.rev-card').forEach((c) => {
    c.classList.toggle('hidden', s !== 'all' && c.dataset.stars !== s);
  });
}

// Rooms & Suites Page: Filter rooms by type, price, and guests
function filterRooms() {
  const typeEl = document.getElementById('filter-type');
  const priceEl = document.getElementById('filter-price');
  const guestsEl = document.getElementById('filter-guests');
  if (!typeEl || !priceEl || !guestsEl) return;

  const type = typeEl.value;
  const price = priceEl.value;
  const guests = guestsEl.value;

  document.querySelectorAll('.room-card').forEach((card) => {
    const matchType = type === 'all' || card.dataset.type === type;
    const matchPrice = price === 'all' || Number(card.dataset.price) <= Number(price);
    const matchGuests = guests === 'all' || Number(card.dataset.guests) >= Number(guests);
    card.classList.toggle('hidden', !(matchType && matchPrice && matchGuests));
  });
}

function resetRoomFilters() {
  const typeEl = document.getElementById('filter-type');
  const priceEl = document.getElementById('filter-price');
  const guestsEl = document.getElementById('filter-guests');
  if (!typeEl || !priceEl || !guestsEl) return;

  typeEl.value = 'all';
  priceEl.value = 'all';
  guestsEl.value = 'all';
  filterRooms();
}

// My Account Page: Switch account tabs
function showTab(id, btn) {
  document.querySelectorAll('.acc-panel').forEach((p) => p.classList.add('hidden'));
  const target = document.getElementById('tab-' + id);
  if (target) target.classList.remove('hidden');

  document.querySelectorAll('.acc-nav').forEach((b) => {
    b.className = 'acc-nav text-left px-3.5 py-2.5 rounded-sm text-light-on-surface-variant hover:bg-light-surface-container-high font-label text-label-lg';
  });
  if (btn) {
    btn.className = 'acc-nav text-left px-3.5 py-2.5 rounded-sm bg-light-primary text-light-on-primary font-label text-label-lg';
  }
}

// Booking Page: Update booking price summary
function updateTotal() {
  const checked = document.querySelector('input[name="selected_room"]:checked');
  const bkRooms = document.getElementById('bk-rooms');
  if (!checked || !bkRooms) return;

  const [name, priceStr] = checked.value.split('|');
  const rooms = Number(bkRooms.value);
  const base = Number(priceStr) * 2 * rooms;
  const tax = Math.round(base * 0.1);
  const total = base + tax;

  const sumRoom = document.getElementById('sum-room');
  const sumCount = document.getElementById('sum-count');
  const sumTax = document.getElementById('sum-tax');
  const sumTotal = document.getElementById('sum-total');

  if (sumRoom) sumRoom.textContent = name;
  if (sumCount) sumCount.textContent = rooms + ' phòng';
  if (sumTax) sumTax.textContent = tax.toLocaleString('vi-VN') + ' ₫';
  if (sumTotal) sumTotal.textContent = total.toLocaleString('vi-VN') + ' ₫';
}

// Gallery Page: Filter gallery items by category
function filterGallery(cat, btn) {
  document.querySelectorAll('.gal-tab').forEach((b) => {
    b.className = 'gal-tab px-4 py-2 rounded-sm border border-light-outline-variant text-light-on-surface-variant font-label text-label-md';
  });
  if (btn) {
    btn.className = 'gal-tab px-4 py-2 rounded-sm bg-light-primary text-light-on-primary font-label text-label-md';
  }
  document.querySelectorAll('.gal-item').forEach((item) => {
    item.classList.toggle('hidden', cat !== 'all' && item.dataset.cat !== cat);
  });
}

// News & Blog Page: Filter blog posts by search text and category
function filterBlog() {
  const searchEl = document.getElementById('blog-search');
  const catEl = document.getElementById('blog-cat');
  if (!searchEl || !catEl) return;

  const q = searchEl.value.toLowerCase();
  const cat = catEl.value;

  document.querySelectorAll('.blog-card').forEach((c) => {
    const matchCat = cat === 'all' || c.dataset.cat === cat;
    const matchText = c.textContent.toLowerCase().includes(q);
    c.classList.toggle('hidden', !(matchCat && matchText));
  });
}
