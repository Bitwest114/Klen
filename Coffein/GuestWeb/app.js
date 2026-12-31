const token = new URLSearchParams(location.search).get("token");
const table = Number(new URLSearchParams(location.search).get("table"));
const productGrid = document.querySelector("#products");
const search = document.querySelector("#search");
const cartDialog = document.querySelector("#cart-dialog");
const cartItems = document.querySelector("#cart-items");
const cartOpen = document.querySelector("#cart-open");
const sendButton = document.querySelector("#send-order");
const message = document.querySelector("#notice");
const cartMessage = document.createElement("p");
cartMessage.className = "notice";
cartMessage.setAttribute("role", "status");
sendButton.before(cartMessage);

let menu = [];
let category = "Усе";
let pickup = false;
const cart = new Map();

function say(text) {
  message.textContent = text;
}

function money(value) {
  return String(value) + " ₴";
}

async function start() {
  if (!token || !Number.isInteger(table) || table < 1 || table > 6) {
    say("Відкрий меню за QR-кодом столика.");
    productGrid.replaceChildren();
    document.querySelector(".categories").hidden = true;
    document.querySelector(".search-wrap").hidden = true;
    return;
  }

  document.querySelector("#table-label").textContent = "Столик " + String(table).padStart(2, "0");
  try {
    const response = await fetch("/api/menu?token=" + encodeURIComponent(token));
    if (!response.ok) throw new Error("Меню тимчасово недоступне.");
    const result = await response.json();
    menu = result.products;
    drawProducts();
    drawCart();
  } catch (error) {
    say(error.message || "Не вдалося відкрити меню. Спробуйте ще раз.");
  }
}

document.querySelectorAll(".service-option").forEach(button => {
  button.addEventListener("click", () => {
    pickup = button.dataset.service === "pickup";
    document.querySelectorAll(".service-option").forEach(option =>
      option.classList.toggle("active", option === button));
    document.querySelector("#table-label").textContent = pickup
      ? "Самовиніс · забрати біля стійки"
      : "Столик " + String(table).padStart(2, "0");
    sendButton.textContent = pickup ? "Замовити на самовиніс" : "Надіслати офіціанту";
  });
});

function drawProducts() {
  const query = search.value.trim().toLocaleLowerCase("uk");
  const products = menu.filter(product =>
    (category === "Усе" || product.category === category)
    && product.name.toLocaleLowerCase("uk").includes(query));

  productGrid.replaceChildren();
  for (const product of products) {
    const card = document.createElement("article");
    card.className = "product";

    const image = document.createElement("img");
    image.className = "product-photo";
    image.src = product.image;
    image.alt = product.name;
    image.loading = "lazy";

    const info = document.createElement("div");
    info.className = "product-info";
    const title = document.createElement("h2");
    title.className = "product-name";
    title.textContent = product.name;

    const footer = document.createElement("div");
    footer.className = "product-bottom";
    const price = document.createElement("span");
    price.className = "price";
    price.textContent = money(product.price);
    const add = document.createElement("button");
    add.className = "add";
    add.type = "button";
    add.textContent = "+";
    add.setAttribute("aria-label", "Додати " + product.name);
    add.addEventListener("click", () => {
      const existing = cart.get(product.imageName);
      if (existing) existing.quantity += 1;
      else cart.set(product.imageName, { product, quantity: 1, comment: "" });
      say(product.name + " додано");
      drawCart();
    });

    footer.append(price, add);
    info.append(title, footer);
    card.append(image, info);
    productGrid.append(card);
  }

  if (products.length === 0) {
    const empty = document.createElement("p");
    empty.className = "empty";
    empty.textContent = "Нічого не знайдено.";
    productGrid.append(empty);
  }
}

function drawCart() {
  const entries = [...cart.values()];
  const quantity = entries.reduce((sum, entry) => sum + entry.quantity, 0);
  const total = entries.reduce((sum, entry) => sum + entry.quantity * entry.product.price, 0);
  document.querySelector("#cart-count").textContent = String(quantity);
  document.querySelector("#cart-total").textContent = money(total);
  document.querySelector("#dialog-total").textContent = money(total);
  document.querySelector("#empty-cart").hidden = entries.length > 0;
  sendButton.disabled = entries.length === 0;

  cartItems.replaceChildren();
  for (const entry of entries) {
    const row = document.createElement("article");
    row.className = "cart-row";

    const header = document.createElement("div");
    header.className = "cart-row-head";
    const name = document.createElement("span");
    name.textContent = entry.product.name;
    const lineTotal = document.createElement("span");
    lineTotal.textContent = money(entry.product.price * entry.quantity);
    header.append(name, lineTotal);

    const controls = document.createElement("div");
    controls.className = "cart-controls";
    const minus = document.createElement("button");
    minus.className = "qty-btn";
    minus.type = "button";
    minus.textContent = "−";
    minus.setAttribute("aria-label", "Зменшити " + entry.product.name);
    minus.addEventListener("click", () => {
      entry.quantity -= 1;
      if (entry.quantity < 1) cart.delete(entry.product.imageName);
      drawCart();
    });
    const count = document.createElement("span");
    count.textContent = String(entry.quantity);
    const plus = document.createElement("button");
    plus.className = "qty-btn";
    plus.type = "button";
    plus.textContent = "+";
    plus.setAttribute("aria-label", "Збільшити " + entry.product.name);
    plus.addEventListener("click", () => {
      if (entry.quantity < 20) entry.quantity += 1;
      drawCart();
    });
    controls.append(minus, count, plus);

    const comment = document.createElement("input");
    comment.className = "comment";
    comment.maxLength = 160;
    comment.placeholder = "Коментар до страви";
    comment.value = entry.comment;
    comment.addEventListener("input", () => { entry.comment = comment.value; });

    row.append(header, controls, comment);
    cartItems.append(row);
  }
}

document.querySelectorAll(".category").forEach(button => {
  button.addEventListener("click", () => {
    category = button.dataset.category;
    document.querySelectorAll(".category").forEach(item => item.classList.toggle("active", item === button));
    drawProducts();
  });
});
search.addEventListener("input", drawProducts);
cartOpen.addEventListener("click", () => cartDialog.showModal());
document.querySelector(".close").addEventListener("click", () => cartDialog.close());

sendButton.addEventListener("click", async () => {
  if (cart.size === 0 || sendButton.disabled) return;
  sendButton.disabled = true;
  cartMessage.textContent = "Надсилаємо замовлення…";
  const items = [...cart.values()].map(entry => ({
    imageName: entry.product.imageName,
    quantity: entry.quantity,
    comment: entry.comment
  }));

  try {
    const response = await fetch("/api/orders", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ token, items, pickup })
    });
    const result = await response.json();
    if (!response.ok) throw new Error(result.message || "Не вдалося надіслати замовлення.");
    cart.clear();
    drawCart();
    cartMessage.textContent = result.message;
    say(pickup ? "Замовлення прийнято. Заберіть його біля стійки."
      : "Замовлення прийнято. Офіціант побачить його в системі.");
  } catch (error) {
    cartMessage.textContent = error.message || "Перевірте підключення та спробуйте ще раз.";
    sendButton.disabled = cart.size === 0;
  }
});

start();
