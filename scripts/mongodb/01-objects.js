db = db.getSiblingDB('Contoso');

db.createUser({
  user: 'appuser',
  pwd: 'passAtword',
  roles: [
    {
      role: 'readWrite',
      db: 'Contoso',
    },
  ],
});

db.createCollection('ContosoPay');