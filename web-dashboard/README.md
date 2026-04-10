# Web Dashboard - Angular

Este es el proyecto de dashboard para visualización de datos de Kafka.

## Inicializar Angular (si tienes Angular CLI)

```bash
cd /home/diego/Projects/personal/crypto-kafka-lab/web-dashboard
ng new . --routing --style=scss --skip-git --skip-tests
```

## O usar npx (sin instalar Angular CLI globalmente)

```bash
cd /home/diego/Projects/personal/crypto-kafka-lab
rm -rf web-dashboard
npx @angular/cli@latest new web-dashboard --routing --style=scss --ssr=false --skip-git --skip-tests
```

## Estructura esperada

```
web-dashboard/
├── src/
│   ├── app/
│   ├── assets/
│   └── ...
├── angular.json
├── package.json
└── tsconfig.json
```
