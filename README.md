<div align="center">

# 🌐 FlowRoute v1.0

**Графический менеджер Split-Tunneling и обхода DPI для Windows 10 / 11**  
*Modern Split-Tunneling & DPI Bypass GUI Manager for Windows 10 / 11*

![Platform](https://shields.io)
![Framework](https://shields.io)
![Release](https://shields.io)
![License](https://shields.io)

[🇷🇺 Русский](#-о-проекте) • [🇺🇸 English](#-about) • [📥 Скачать v1.0 / Download](https://github.com)

</div>

---

## 🇷🇺 О проекте

**FlowRoute** — это современная графическая оболочка с открытым исходным кодом (C# / .NET 10 / WPF) для управления обходом DPI (`winws.exe` / `WinDivert`) и раздельным туннелированием трафика. Программа избавляет от необходимости править чёрные `.bat`-скрипты вручную и позволяет гибко разделять трафик: браузеры и голосовые чаты работают без ограничений, а онлайн-игры идут напрямую с минимальным пингом.

> ⚠️ **Предупреждение о Windows SmartScreen:**  
> Поскольку программа является бесплатным open-source проектом без коммерческой цифровой подписи, при первом запуске может появиться окно защиты **Microsoft Defender SmartScreen**. Нажмите **«Подробнее»** → **«Выполнить в любом случае»**. Весь исходный код полностью открыт в этом репозитории.

### ✨ Ключевые возможности

* ⚡ **Умная панель управления (Bento UI):** запуск, остановка и перезапуск движка в 1 клик, живой таймер сессии и быстрый выбор стратегии прямо с главного экрана.
* 🧪 **Авто-бенчмарк стратегий:** автоматическое тестирование доступных стратегий с замером реальной задержки (TLS/HTTP пинг) до целевых сервисов.
* 🔀 **Split-Tunneling по приложениям:** удобное разделение программ на два списка — **«Через обход DPI»** (Discord, браузеры) и **«Напрямую (Игры)»** для сохранения идеального пинга и джиттера.
* 📝 **Редактор списков доменов:** встроенное управление `hostlist-custom.txt` и `ipset-exclude.txt` без сторонних редакторов.
* 📡 **Сетевая диагностика:** проверка доступности Web/API, голосовых серверов Discord (UDP/RTC), DNS-серверов и замер пинга.
* 🌍 **Локализация на лету:** мгновенное переключение между русским (`RU`) и английским (`EN`) языками без перезапуска окна.

### 🚀 Установка и запуск

1. Скачайте архив с релизом в разделе **[Releases](https://github.com)**.
2. Распакуйте в удобную папку (убедитесь, что в подпапке `bin/` находятся бинарные файлы `winws.exe` и драйвер `WinDivert`).
3. Запустите **`FlowRoute.exe`** от имени **Администратора**.

---

## 🇺🇸 About

**FlowRoute** is a clean, open-source graphical manager (C# / .NET 10 / WPF) for DPI circumvention (`winws.exe` / `WinDivert`) and application-level Split-Tunneling on **Windows 10 and Windows 11**.

### ✨ Key Features
* **Bento Grid Dashboard:** 1-click engine toggle, live session uptime, and instant strategy switching.
* **Strategy Benchmark:** automated latency testing across configured DPI bypass strategies.
* **App-Based Split-Tunneling:** separate apps into DPI bypass tunnel (Discord, browsers) and direct low-latency routing (online games).
* **Built-in Domain Lists & Diagnostics:** edit `hostlist` / `ipset` exclusions and test Discord RTC, DNS, and ping directly in the app.
