Coloca aqui los prefabs realistas para reemplazar automaticamente los modelos demo.

Nombres esperados (exactos, sin extension en el path):
- Heart.prefab
- Aorta.prefab
- Lungs.prefab
- Trachea.prefab
- Brain.prefab
- NervousSystem.prefab
- Liver.prefab
- Stomach.prefab
- Kidneys.prefab

Ruta final de ejemplo:
Assets/Resources/RealisticOrgans/Heart.prefab

Reglas recomendadas para buen realismo:
1) El prefab debe tener MeshRenderer y materiales PBR.
2) Escala de importacion: 1.0 (aplicar transform en DCC si es posible).
3) Texturas recomendadas: BaseColor, Normal, Roughness/Metallic.
4) Mantener pivote cerca del centro inferior del organo.

El script HumanBodyMenuDemoBootstrap intentara cargar estos prefabs por Resources.
Si no existen, usa el modelo demo automaticamente.
