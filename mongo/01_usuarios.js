// Ejecutar con:  mongosh mongo/01_usuarios.js
// Usuario de prueba: ADMIN / Admin123*
const base = db.getSiblingDB('sigh_gr04');

base.XEUSU_USUAR.updateOne(
    { _id: 'ADMIN' },
    { $setOnInsert: {
        PEPER_CODIGO: null,
        XEEST_CODIGO: 'A',
        XEUSU_PASWD: 'pbkdf2_sha256$600000$oae98u+PXnnTTa9uUJReRQ==$sRxqrGfCwk135cb7B/Z7If2K0vFHUNEM7EXgUMd+Hys=',
        XEUSU_INTFAL: NumberInt(0)
    } },
    { upsert: true }
);

printjson(base.XEUSU_USUAR.find({}, { XEUSU_PASWD: 0 }).toArray());
