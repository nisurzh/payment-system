<script setup>
import AppHeader from './components/AppHeader.vue'
</script>

<template>
  <AppHeader />

  <main>
    <router-view />
  </main>
</template>

<style>
body {
  margin: 0;
  font-family: Arial, sans-serif;
  background: #f3f5f8;
  color: #243247;
}

* {
  box-sizing: border-box;
}

header {
  background: #243b55;
  color: white;
  padding: 24px max(20px, calc((100% - 1000px) / 2));
}

h1 {
  font-size: 24px;
  margin: 0 0 18px;
}

nav {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

nav a, button {
  font: inherit;
  border: 1px solid #aebbd0;
  background: white;
  color: #243b55;
  border-radius: 5px;
  padding: 9px 16px;
  cursor: pointer;
  text-decoration: none;
}

nav a.router-link-exact-active, form button {
  background: #235d9e;
  border-color: #235d9e;
  color: white;
}

a:focus-visible,
button:focus-visible,
input:focus-visible,
textarea:focus-visible {
  outline: 3px solid #537dbe;
  outline-offset: 3px;
}

main {
  max-width: 1320px;
  margin: 28px auto;
  padding: 0 16px;
}

section {
  background: white;
  border: 1px solid #d6dde6;
  border-radius: 8px;
  padding: 24px;
}

h2 {
  margin: 0 0 18px;
  font-size: 21px;
}

.table-wrap {
  overflow-x: auto;
}

table {
  width: 100%;
  border-collapse: collapse;
}

th, td {
  padding: 12px;
  text-align: left;
  border: 1px solid #d6dde6;
}

th {
  background: #edf2f8;
}

form {
  max-width: 520px;
  display: flex;
  flex-direction: column;
  gap: 8px;
}

label {
  font-weight: bold;
  margin-top: 6px;
}

input, textarea, select {
  font: inherit;
  padding: 10px;
  border: 1px solid #9aa8bb;
  border-radius: 4px;
  width: 100%;
}

textarea {
  resize: vertical;
}

form button {
  align-self: flex-start;
  margin-top: 10px;
}
</style>