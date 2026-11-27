# Promoção e rollback

## Identificação do artefato
A imagem Docker é identificada pelo SHA do commit que gerou o build.
O GitHub Actions publica o artefato com o mesmo identificador.

## Ambiente de teste
A aplicação foi executada em contêiner Docker, com configuração fornecida externamente.
O Health Check de liveness foi aprovado.

## Promoção
Após a aprovação dos testes e do Health Check, a mesma imagem validada deve ser promovida ao ambiente de produção, sem reconstrução. As configurações e credenciais são fornecidas pelo ambiente de destino.

## Rollback
A versão anterior deve ser mantida disponível. Caso a nova versão apresente falhas, o contêiner atual deve ser substituído pela imagem identificada pelo SHA da versão anterior. Após a substituição, o Health Check deve ser executado novamente.

## Registro da execução
O pipeline válido foi executado no GitHub Actions. A imagem e o artefato foram associados ao commit correspondente.
A execução de promoção e rollback em produção não foi realizada, pois não há ambiente de produção configurado nesta atividade.
