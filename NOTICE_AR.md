# إسناد وتراخيص — CozyClicker (نسخة عربية أوفلاين)

## اللعبة الأصلية
- **CozyClicker / BadBoyClicker** من AndreyFH3
  https://github.com/AndreyFH3/CozyClicker (commit 80c745e743e3e6c3b8a8effee660c41bc8727aba)
- الترخيص: **MIT** — انظر `LICENSE` (Copyright (c) 2026 Andrey).

## مكونات خارجية داخل المشروع
- **Zenject / Extenject** — MIT (Modest Tree Media) — `Assets/Plugins/Zenject/LICENSE.txt`
- **DOTween** (النسخة المجانية) — © Daniele Giardini / Demigiant.
  يُستخدم داخل اللعبة وفق ترخيص DOTween: http://dotween.demigiant.com/license.php
  لا يُعاد توزيعه كأصل مستقل.
- **TextMeshPro / Unity packages** — وفق تراخيص Unity.
- **Nunito** (خط اللعبة الأصلي) — SIL Open Font License 1.1.
- **Tajawal** (الخط العربي المضاف) — SIL Open Font License 1.1 —
  `Assets/Data/Sprites/Font/Arabic/OFL.txt`
- **PluginYG2 / Yandex Games SDK** كان في المشروع الأصلي بترخيص CC0،
  وحُذف من هذه النسخة لأنها أوفلاين بالكامل.

## تعديلات هذه النسخة (دون أنظمة لعب جديدة)
- استبدال Yandex Payments بشراء تجريبي محلي فوري بضغطة واحدة أوفلاين.
- استبدال الإعلانات المكافئة بمنح فوري للمكافأة.
- استبدال الحفظ السحابي بحفظ محلي JSON على الجهاز.
- لوحة متصدرين محلية، وتعطيل التحليلات والإعلانات البينية.
- ترجمة عربية كاملة (355 مفتاحًا) كلغة افتراضية، مع تشكيل حروف وRTL
  وخط Tajawal كخط احتياطي في TextMeshPro.
- إعدادات Android: بلا صلاحية إنترنت، ARM64، Android 8.0+.
