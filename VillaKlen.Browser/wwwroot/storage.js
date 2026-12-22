globalThis.klenStorage = {
    read: () => localStorage.getItem("klen-orders"),
    write: (json) => localStorage.setItem("klen-orders", json)
};
