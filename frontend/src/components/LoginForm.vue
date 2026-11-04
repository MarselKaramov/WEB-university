<script></script>

<template>
  <form @submit.prevent>
    <h1>Вход</h1>

    <label for="login">Логин</label>
    <input id="login" name="login" autofocus>

    <label for="pass">Пароль</label>
    <input id="pass" name="pass" type="password">

    <button>Войти</button>
  </form>
</template>

<style scoped>
form {
  width: 100%;
  max-width: 400px;
  padding: 28px;
  display: flex;
  flex-direction: column;
  gap: 8px;
  background: var(--surface);
  border: 1px solid var(--border);
  border-radius: var(--radius);
  box-shadow: var(--shadow);
}

h1 {
  margin: 0 0 12px;
  font-size: 1.5rem;
  font-weight: 700;
  color: var(--primary);
  text-align: center;
}

label {
  font-size: 0.9rem;
  font-weight: 500;
  color: var(--text-muted);
}

input {
  margin-bottom: 8px;
  padding: 10px 12px;
  border: 1px solid var(--border);
  border-radius: var(--radius);
  outline: none;
  background: #fff;
}

input:focus {
  border-color: var(--primary);
}

button {
  margin-top: 8px;
  padding: 10px 14px;
  color: #fff;
  font-weight: 600;
  background: var(--primary);
  border: none;
  border-radius: var(--radius);
  cursor: pointer;
}

button:hover {
  background: var(--primary-hover);
}
</style>
