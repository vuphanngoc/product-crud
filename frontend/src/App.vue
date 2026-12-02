<script setup>
import { ref, onMounted } from 'vue'
import { productApi } from './api/productApi'

const products = ref([])
const error = ref('')
const editingId = ref(null) // null = đang thêm mới, có số = đang sửa
const form = ref({ name: '', price: 0, quantity: 0 })

// READ
async function loadProducts() {
  try {
    error.value = ''
    products.value = await productApi.getAll()
  } catch (e) {
    error.value = 'Không gọi được backend: ' + e.message
  }
}

// CREATE hoặc UPDATE
async function save() {
  try {
    error.value = ''
    if (editingId.value) {
      await productApi.update(editingId.value, form.value)
    } else {
      await productApi.create(form.value)
    }
    resetForm()
    await loadProducts()
  } catch (e) {
    error.value = e.message
  }
}

function startEdit(product) {
  editingId.value = product.id
  form.value = { name: product.name, price: product.price, quantity: product.quantity }
}

function resetForm() {
  editingId.value = null
  form.value = { name: '', price: 0, quantity: 0 }
}

// DELETE
async function remove(product) {
  if (!confirm(`Xoá "${product.name}"?`)) return
  try {
    await productApi.remove(product.id)
    await loadProducts()
  } catch (e) {
    error.value = e.message
  }
}

const formatPrice = (v) => v.toLocaleString('vi-VN') + ' ₫'

onMounted(loadProducts)
</script>

<template>
  <main class="container">
    <h1>Quản lý sản phẩm</h1>

    <p v-if="error" class="error">{{ error }}</p>

    <form class="card" @submit.prevent="save">
      <h2>{{ editingId ? 'Sửa sản phẩm #' + editingId : 'Thêm sản phẩm' }}</h2>
      <label>Tên <input v-model="form.name" required placeholder="VD: Màn hình" /></label>
      <label>Giá <input v-model.number="form.price" type="number" min="0" /></label>
      <label>Số lượng <input v-model.number="form.quantity" type="number" min="0" /></label>
      <div class="actions">
        <button type="submit">{{ editingId ? 'Cập nhật' : 'Thêm' }}</button>
        <button v-if="editingId" type="button" class="secondary" @click="resetForm">Huỷ</button>
      </div>
    </form>

    <table class="card">
      <thead>
        <tr><th>ID</th><th>Tên</th><th>Giá</th><th>Số lượng</th><th></th></tr>
      </thead>
      <tbody>
        <tr v-for="p in products" :key="p.id">
          <td>{{ p.id }}</td>
          <td>{{ p.name }}</td>
          <td>{{ formatPrice(p.price) }}</td>
          <td>{{ p.quantity }}</td>
          <td class="row-actions">
            <button class="secondary" @click="startEdit(p)">Sửa</button>
            <button class="danger" @click="remove(p)">Xoá</button>
          </td>
        </tr>
        <tr v-if="products.length === 0">
          <td colspan="5" class="empty">Chưa có sản phẩm nào</td>
        </tr>
      </tbody>
    </table>
  </main>
</template>
