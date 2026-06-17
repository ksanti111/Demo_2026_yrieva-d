# 1. Инициализируем Git в папке
git init

# 2. Добавляем все файлы
git add .

# 3. Делаем первый коммит (сохраняем состояние)
git commit -m "Первый коммит: подготовка к ДЭ"

# 4. Добавляем ссылку на твой репозиторий на GitHub
# 🔧 ЗДЕСЬ МЕНЯЙ: ivanov2026 → твой логин на GitHub
git remote add origin https://github.com/ivanov2026/DEMO_2026.git

# 5. Переименовываем ветку (если нужно)
git branch -M main

# 6. Заливаем всё на GitHub
git push -u origin main