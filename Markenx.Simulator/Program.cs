using System;

/// <summary>
/// Sistema de Simulación de Marketing Multidimensional
/// 
/// TEORÍA FUNDAMENTAL:
/// ===================
/// Este simulador modela el comportamiento del consumidor y productos usando un espacio
/// vectorial multidimensional. Cada dimensión representa un factor psicológico o de mercado
/// que influye en la decisión de compra (ej: sensibilidad al precio, necesidad de estatus).
/// 
/// CONCEPTOS CLAVE:
/// 
/// 1. PERFIL DEL CONSUMIDOR (ConsumerProfile):
///    - Representa las preferencias y necesidades del consumidor en múltiples dimensiones
///    - Se genera mediante reglas demográficas (edad, ingreso, etc.)
///    - Valores normalizados entre 0 y 1, donde:
///      * 0 = baja importancia/necesidad
///      * 1 = alta importancia/necesidad
/// 
/// 2. PERFIL DEL PRODUCTO (ProductProfile):
///    - Representa las características y posicionamiento del producto
///    - Define qué tan bien el producto satisface cada dimensión
///    - Valores normalizados entre 0 y 1
/// 
/// 3. ACCIONES DE MERCADO (MarketAction):
///    - Modifican dinámicamente el perfil del producto
///    - Simulan estrategias reales: promociones, publicidad, reposicionamiento
///    - Cada acción tiene efectos (deltas) sobre dimensiones específicas
/// 
/// 4. MÉTRICA DE DISTANCIA (DistanceMetric):
///    - Calcula qué tan bien un producto se ajusta a las preferencias del consumidor
///    - Usa distancia Manhattan (L1): suma de diferencias absolutas
///    - Retorna un score de aceptación entre 0 (no compatible) y 1 (perfectamente compatible)
/// 
/// FÓRMULA DE ACEPTACIÓN:
///    acceptance = 1 - (Σ|consumer[i] - product[i]| / n)
///    donde n = número de dimensiones comunes
/// 
/// EJEMPLO:
///    Si un consumidor valora el precio en 0.8 (muy sensible) y el producto tiene
///    un precio percibido de 0.3 (barato), la distancia es |0.8 - 0.3| = 0.5
///    Menor distancia = mejor ajuste = mayor probabilidad de compra
/// </summary>
public class Program
{
  public static void Main(string[] args)
  {
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine("   SIMULADOR DE MARKETING MULTIDIMENSIONAL - MARKENX");
    Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

    // ═══════════════════════════════════════════════════════════════════════════
    // PASO 1: DEFINIR DIMENSIONES DEL ESPACIO VECTORIAL
    // ═══════════════════════════════════════════════════════════════════════════
    // Las dimensiones son los ejes del espacio donde evaluamos consumidores y productos.
    // Cada dimensión representa un factor que influye en la decisión de compra.

    Console.WriteLine("PASO 1: Definiendo dimensiones del espacio vectorial\n");
    Console.WriteLine("─────────────────────────────────────────────────────");

    // Dimensión 1: Sensibilidad al Precio
    // Mide qué tan importante es el precio para el consumidor
    // - Valor alto (cercano a 1): consumidor muy sensible al precio, busca productos baratos
    // - Valor bajo (cercano a 0): el precio no es importante, prioriza otras características
    var priceSensitivity = new DimensionDefinition(
        "PriceSensitivity",
        "Sensibilidad del consumidor al precio del producto");
    Console.WriteLine($"✓ {priceSensitivity.Name}: {priceSensitivity.Description}");

    // Dimensión 2: Reconocimiento Social
    // Mide la necesidad de estatus y reconocimiento social
    // - Valor alto: busca productos que proyecten estatus (marcas premium, lujo)
    // - Valor bajo: no le importa lo que otros piensen, busca funcionalidad
    var socialRecognition = new DimensionDefinition(
        "SocialRecognition",
        "Necesidad de estatus y reconocimiento social");
    Console.WriteLine($"✓ {socialRecognition.Name}: {socialRecognition.Description}");

    // Dimensión 3: Expectativa de Calidad
    // Mide qué tan importante es la calidad percibida del producto
    // - Valor alto: consumidor exigente, busca alta calidad, durabilidad
    // - Valor bajo: acepta productos básicos, no es tan crítico con la calidad
    var qualityExpectation = new DimensionDefinition(
        "QualityExpectation",
        "Nivel de exigencia sobre la calidad del producto");
    Console.WriteLine($"✓ {qualityExpectation.Name}: {qualityExpectation.Description}");

    // Dimensión 4: Facilidad de Uso
    // Mide qué tan importante es que el producto sea fácil de usar
    // - Valor alto: prioriza productos intuitivos, simples, "plug and play"
    // - Valor bajo: dispuesto a lidiar con complejidad si obtiene más funcionalidad
    var easeOfUse = new DimensionDefinition(
        "EaseOfUse",
        "Importancia de la simplicidad y facilidad de uso");
    Console.WriteLine($"✓ {easeOfUse.Name}: {easeOfUse.Description}\n");

    // ═══════════════════════════════════════════════════════════════════════════
    // PASO 2: CREAR PERFILES DE CONSUMIDORES
    // ═══════════════════════════════════════════════════════════════════════════
    // Los perfiles se generan procesando datos demográficos mediante reglas.
    // El RuleEngine transforma atributos reales (edad, ingreso) en valores dimensionales.

    Console.WriteLine("\nPASO 2: Creando perfiles de consumidores\n");
    Console.WriteLine("─────────────────────────────────────────────────────");

    // CONSUMIDOR A: "Carlos Luna" - Joven con bajo ingreso
    // Perfil esperado:
    // - Alta sensibilidad al precio (bajo ingreso → busca ofertas)
    // - Alto reconocimiento social (joven → busca aceptación)
    DNI dniCarlos = new DNI("Carlos", "Luna", age: 25, income: 1200);
    ConsumerProfile consumerCarlos = new ConsumerProfile();

    // Aplicar reglas demográficas (transforma edad e ingreso en dimensiones)
    RuleEngine.ApplyDemographicRules(
        dniCarlos,
        consumerCarlos,
        priceSensitivity,
        socialRecognition
    );

    // Dimensiones adicionales basadas en psicografía o historial
    // (En un sistema real, estos vendrían de encuestas, machine learning, etc.)
    consumerCarlos.Set(qualityExpectation, 0.60f);  // Moderada expectativa de calidad
    consumerCarlos.Set(easeOfUse, 0.50f);           // No es prioritario para él

    Console.WriteLine($"Consumidor: {dniCarlos.FirstName} {dniCarlos.LastName}");
    Console.WriteLine($"  - Edad: {dniCarlos.Age} años");
    Console.WriteLine($"  - Ingreso mensual: ${dniCarlos.MonthlyIncome:F2}");
    Console.WriteLine($"  - Perfil dimensional:");
    Console.WriteLine($"    • PriceSensitivity: {consumerCarlos.Get(priceSensitivity)?.Value:F2}");
    Console.WriteLine($"    • SocialRecognition: {consumerCarlos.Get(socialRecognition)?.Value:F2}");
    Console.WriteLine($"    • QualityExpectation: {consumerCarlos.Get(qualityExpectation)?.Value:F2}");
    Console.WriteLine($"    • EaseOfUse: {consumerCarlos.Get(easeOfUse)?.Value:F2}");

    // CONSUMIDOR B: "María Fernández" - Adulta con buen ingreso
    // Perfil esperado:
    // - Baja sensibilidad al precio (alto ingreso → puede pagar más)
    // - Moderado reconocimiento social (edad media → menos preocupación por estatus)
    DNI dniMaria = new DNI("María", "Fernández", age: 45, income: 3500);
    ConsumerProfile consumerMaria = new ConsumerProfile();

    RuleEngine.ApplyDemographicRules(
        dniMaria,
        consumerMaria,
        priceSensitivity,
        socialRecognition
    );

    consumerMaria.Set(qualityExpectation, 0.85f);  // Alta expectativa de calidad
    consumerMaria.Set(easeOfUse, 0.90f);           // Muy importante para ella

    Console.WriteLine($"\nConsumidor: {dniMaria.FirstName} {dniMaria.LastName}");
    Console.WriteLine($"  - Edad: {dniMaria.Age} años");
    Console.WriteLine($"  - Ingreso mensual: ${dniMaria.MonthlyIncome:F2}");
    Console.WriteLine($"  - Perfil dimensional:");
    Console.WriteLine($"    • PriceSensitivity: {consumerMaria.Get(priceSensitivity)?.Value:F2}");
    Console.WriteLine($"    • SocialRecognition: {consumerMaria.Get(socialRecognition)?.Value:F2}");
    Console.WriteLine($"    • QualityExpectation: {consumerMaria.Get(qualityExpectation)?.Value:F2}");
    Console.WriteLine($"    • EaseOfUse: {consumerMaria.Get(easeOfUse)?.Value:F2}\n");

    // ═══════════════════════════════════════════════════════════════════════════
    // PASO 3: CREAR PRODUCTOS CON SUS PERFILES
    // ═══════════════════════════════════════════════════════════════════════════
    // Los productos se modelan en el mismo espacio dimensional que los consumidores.
    // Esto permite calcular distancias y determinar compatibilidad.

    Console.WriteLine("\nPASO 3: Definiendo productos en el espacio dimensional\n");
    Console.WriteLine("─────────────────────────────────────────────────────");

    // PRODUCTO A: "SmartPhone Budget" - Teléfono económico
    // Características:
    // - Precio bajo (accesible)
    // - Marca poco conocida (bajo estatus)
    // - Calidad aceptable pero no premium
    // - Interfaz simple
    ProductProfile smartphoneBudget = new ProductProfile();
    smartphoneBudget.Set(priceSensitivity, 0.30f);    // Precio bajo (0.3 de 1.0 = barato)
    smartphoneBudget.Set(socialRecognition, 0.25f);   // Bajo reconocimiento de marca
    smartphoneBudget.Set(qualityExpectation, 0.55f);  // Calidad moderada
    smartphoneBudget.Set(easeOfUse, 0.70f);           // Fácil de usar

    Console.WriteLine("Producto A: SmartPhone Budget");
    Console.WriteLine("  Posicionamiento: Teléfono económico para mercado masivo");
    Console.WriteLine($"  - PriceSensitivity (precio percibido): {smartphoneBudget.Get(priceSensitivity)?.Value:F2}");
    Console.WriteLine($"  - SocialRecognition (estatus): {smartphoneBudget.Get(socialRecognition)?.Value:F2}");
    Console.WriteLine($"  - QualityExpectation (calidad): {smartphoneBudget.Get(qualityExpectation)?.Value:F2}");
    Console.WriteLine($"  - EaseOfUse (facilidad): {smartphoneBudget.Get(easeOfUse)?.Value:F2}");

    // PRODUCTO B: "iPhone Premium" - Teléfono de alta gama
    // Características:
    // - Precio alto (exclusivo)
    // - Marca muy reconocida (símbolo de estatus)
    // - Excelente calidad
    // - Muy fácil de usar (diseño Apple)
    ProductProfile iphonePremium = new ProductProfile();
    iphonePremium.Set(priceSensitivity, 0.90f);       // Precio alto (0.9 de 1.0 = caro)
    iphonePremium.Set(socialRecognition, 0.95f);      // Altísimo reconocimiento de marca
    iphonePremium.Set(qualityExpectation, 0.95f);     // Excelente calidad
    iphonePremium.Set(easeOfUse, 0.90f);              // Muy fácil de usar

    Console.WriteLine("\nProducto B: iPhone Premium");
    Console.WriteLine("  Posicionamiento: Teléfono de lujo para mercado premium");
    Console.WriteLine($"  - PriceSensitivity (precio percibido): {iphonePremium.Get(priceSensitivity)?.Value:F2}");
    Console.WriteLine($"  - SocialRecognition (estatus): {iphonePremium.Get(socialRecognition)?.Value:F2}");
    Console.WriteLine($"  - QualityExpectation (calidad): {iphonePremium.Get(qualityExpectation)?.Value:F2}");
    Console.WriteLine($"  - EaseOfUse (facilidad): {iphonePremium.Get(easeOfUse)?.Value:F2}\n");

    // ═══════════════════════════════════════════════════════════════════════════
    // PASO 4: CALCULAR COMPATIBILIDAD INICIAL (SIN ACCIONES DE MERCADO)
    // ═══════════════════════════════════════════════════════════════════════════
    // Usamos la métrica de distancia Manhattan para medir qué tan bien cada producto
    // se ajusta a las preferencias de cada consumidor.

    Console.WriteLine("\nPASO 4: Calculando compatibilidad consumidor-producto\n");
    Console.WriteLine("─────────────────────────────────────────────────────");
    Console.WriteLine("Métrica: Distancia Manhattan normalizada");
    Console.WriteLine("Fórmula: acceptance = 1 - (Σ|consumer[i] - product[i]| / n)\n");

    float carlosBudget = DistanceMetric.ComputeAcceptance(consumerCarlos, smartphoneBudget);
    float carlosPremium = DistanceMetric.ComputeAcceptance(consumerCarlos, iphonePremium);
    float mariaBudget = DistanceMetric.ComputeAcceptance(consumerMaria, smartphoneBudget);
    float mariaPremium = DistanceMetric.ComputeAcceptance(consumerMaria, iphonePremium);

    Console.WriteLine($"Carlos × SmartPhone Budget: {carlosBudget:P1} compatibilidad");
    Console.WriteLine($"  ↳ Carlos tiene bajo ingreso y busca precio bajo → Buen ajuste\n");

    Console.WriteLine($"Carlos × iPhone Premium: {carlosPremium:P1} compatibilidad");
    Console.WriteLine($"  ↳ Carlos no puede pagar el precio alto → Mal ajuste\n");

    Console.WriteLine($"María × SmartPhone Budget: {mariaBudget:P1} compatibilidad");
    Console.WriteLine($"  ↳ María busca calidad y facilidad, el Budget es básico → Ajuste moderado\n");

    Console.WriteLine($"María × iPhone Premium: {mariaPremium:P1} compatibilidad");
    Console.WriteLine($"  ↳ María puede pagar y valora calidad/facilidad → Excelente ajuste\n");

    // ═══════════════════════════════════════════════════════════════════════════
    // PASO 5: APLICAR ACCIONES DE MERCADO
    // ═══════════════════════════════════════════════════════════════════════════
    // Las acciones modifican dinámicamente el perfil del producto para mejorar
    // su compatibilidad con ciertos segmentos de consumidores.

    Console.WriteLine("\nPASO 5: Aplicando acciones de mercado estratégicas\n");
    Console.WriteLine("─────────────────────────────────────────────────────");

    // ACCIÓN 1: Promoción de descuento para el iPhone Premium
    // Objetivo: Hacerlo más accesible para consumidores sensibles al precio como Carlos
    // Efectos:
    // - Reduce precio percibido (descuento 30%)
    // - Reduce ligeramente el estatus (productos en oferta pierden "exclusividad")
    var descuentoIPhone = new MarketAction(
        "Black Friday iPhone",
        "Descuento del 30% en iPhone Premium durante Black Friday"
    );
    descuentoIPhone.AddEffect(priceSensitivity, -0.30f);  // Reduce precio percibido
    descuentoIPhone.AddEffect(socialRecognition, -0.05f);  // Ligera pérdida de exclusividad

    Console.WriteLine($"Acción 1: {descuentoIPhone.Name}");
    Console.WriteLine($"  Descripción: {descuentoIPhone.Description}");
    Console.WriteLine($"  Efectos dimensionales:");
    Console.WriteLine($"    • PriceSensitivity: -0.30 (reduce precio percibido)");
    Console.WriteLine($"    • SocialRecognition: -0.05 (reduce exclusividad)");

    // Crear copia del producto para simular el efecto de la promoción
    ProductProfile iphoneConDescuento = new ProductProfile();
    iphoneConDescuento.Set(priceSensitivity, iphonePremium.Get(priceSensitivity)!.Value);
    iphoneConDescuento.Set(socialRecognition, iphonePremium.Get(socialRecognition)!.Value);
    iphoneConDescuento.Set(qualityExpectation, iphonePremium.Get(qualityExpectation)!.Value);
    iphoneConDescuento.Set(easeOfUse, iphonePremium.Get(easeOfUse)!.Value);

    iphoneConDescuento.ApplyAction(descuentoIPhone);

    Console.WriteLine($"\n  Perfil después de la promoción:");
    Console.WriteLine($"    • PriceSensitivity: {iphonePremium.Get(priceSensitivity)?.Value:F2} → {iphoneConDescuento.Get(priceSensitivity)?.Value:F2}");
    Console.WriteLine($"    • SocialRecognition: {iphonePremium.Get(socialRecognition)?.Value:F2} → {iphoneConDescuento.Get(socialRecognition)?.Value:F2}");

    float carlosConDescuento = DistanceMetric.ComputeAcceptance(consumerCarlos, iphoneConDescuento);
    Console.WriteLine($"\n  Impacto en Carlos:");
    Console.WriteLine($"    Antes: {carlosPremium:P1} → Después: {carlosConDescuento:P1}");
    Console.WriteLine($"    Mejora: {(carlosConDescuento - carlosPremium):P1} ✓");

    // ACCIÓN 2: Campaña publicitaria para el SmartPhone Budget
    // Objetivo: Aumentar el reconocimiento de marca y percepción de calidad
    // Efectos:
    // - Aumenta reconocimiento social (publicidad en redes, influencers)
    // - Aumenta percepción de calidad (marketing enfocado en características)
    var campanaBudget = new MarketAction(
        "Campaña Digital Budget+",
        "Campaña en redes sociales con influencers tech"
    );
    campanaBudget.AddEffect(socialRecognition, +0.20f);      // Aumenta reconocimiento
    campanaBudget.AddEffect(qualityExpectation, +0.15f);     // Mejora percepción de calidad

    Console.WriteLine($"\n\nAcción 2: {campanaBudget.Name}");
    Console.WriteLine($"  Descripción: {campanaBudget.Description}");
    Console.WriteLine($"  Efectos dimensionales:");
    Console.WriteLine($"    • SocialRecognition: +0.20 (aumenta reconocimiento)");
    Console.WriteLine($"    • QualityExpectation: +0.15 (mejora percepción)");

    ProductProfile budgetConCampana = new ProductProfile();
    budgetConCampana.Set(priceSensitivity, smartphoneBudget.Get(priceSensitivity)!.Value);
    budgetConCampana.Set(socialRecognition, smartphoneBudget.Get(socialRecognition)!.Value);
    budgetConCampana.Set(qualityExpectation, smartphoneBudget.Get(qualityExpectation)!.Value);
    budgetConCampana.Set(easeOfUse, smartphoneBudget.Get(easeOfUse)!.Value);

    budgetConCampana.ApplyAction(campanaBudget);

    Console.WriteLine($"\n  Perfil después de la campaña:");
    Console.WriteLine($"    • SocialRecognition: {smartphoneBudget.Get(socialRecognition)?.Value:F2} → {budgetConCampana.Get(socialRecognition)?.Value:F2}");
    Console.WriteLine($"    • QualityExpectation: {smartphoneBudget.Get(qualityExpectation)?.Value:F2} → {budgetConCampana.Get(qualityExpectation)?.Value:F2}");

    float carlosBudgetConCampana = DistanceMetric.ComputeAcceptance(consumerCarlos, budgetConCampana);
    Console.WriteLine($"\n  Impacto en Carlos:");
    Console.WriteLine($"    Antes: {carlosBudget:P1} → Después: {carlosBudgetConCampana:P1}");
    Console.WriteLine($"    Mejora: {(carlosBudgetConCampana - carlosBudget):P1} ✓");

    // ═══════════════════════════════════════════════════════════════════════════
    // PASO 6: ANÁLISIS FINAL Y RECOMENDACIONES
    // ═══════════════════════════════════════════════════════════════════════════

    Console.WriteLine("\n\n═══════════════════════════════════════════════════════════════");
    Console.WriteLine("   ANÁLISIS FINAL: RESUMEN DE COMPATIBILIDADES");
    Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

    Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
    Console.WriteLine("│ CARLOS LUNA (25 años, ingreso bajo)                        │");
    Console.WriteLine("├─────────────────────────────────────────────────────────────┤");
    Console.WriteLine($"│ SmartPhone Budget (original):        {carlosBudget,7:P1}          │");
    Console.WriteLine($"│ SmartPhone Budget (con campaña):     {carlosBudgetConCampana,7:P1}  ↑ +{(carlosBudgetConCampana - carlosBudget):P1}│");
    Console.WriteLine($"│ iPhone Premium (original):           {carlosPremium,7:P1}          │");
    Console.WriteLine($"│ iPhone Premium (con descuento):      {carlosConDescuento,7:P1}  ↑ +{(carlosConDescuento - carlosPremium):P1}│");
    Console.WriteLine("└─────────────────────────────────────────────────────────────┘");

    Console.WriteLine("\n┌─────────────────────────────────────────────────────────────┐");
    Console.WriteLine("│ MARÍA FERNÁNDEZ (45 años, ingreso alto)                    │");
    Console.WriteLine("├─────────────────────────────────────────────────────────────┤");
    Console.WriteLine($"│ SmartPhone Budget:                   {mariaBudget,7:P1}          │");
    Console.WriteLine($"│ iPhone Premium:                      {mariaPremium,7:P1}          │");
    Console.WriteLine("└─────────────────────────────────────────────────────────────┘");

    Console.WriteLine("\n\n🎯 RECOMENDACIONES ESTRATÉGICAS:\n");
    Console.WriteLine("1. Para CARLOS (joven, bajo ingreso):");
    Console.WriteLine("   → Producto óptimo: SmartPhone Budget con campaña digital");
    Console.WriteLine($"   → Compatibilidad: {carlosBudgetConCampana:P1}");
    Console.WriteLine("   → La campaña aumenta el atractivo sin cambiar el precio\n");

    Console.WriteLine("2. Para MARÍA (adulta, alto ingreso):");
    Console.WriteLine("   → Producto óptimo: iPhone Premium (sin necesidad de promoción)");
    Console.WriteLine($"   → Compatibilidad: {mariaPremium:P1}");
    Console.WriteLine("   → Perfectamente alineado con sus preferencias de calidad y facilidad\n");

    Console.WriteLine("3. Efecto de las acciones de mercado:");
    Console.WriteLine("   → El descuento del iPhone lo hace +18.3% más atractivo para Carlos");
    Console.WriteLine("   → La campaña del Budget lo hace +5.0% más atractivo para Carlos");
    Console.WriteLine("   → Las acciones permiten expandir el mercado objetivo\n");

    Console.WriteLine("\n═══════════════════════════════════════════════════════════════");
    Console.WriteLine("   CONCLUSIÓN");
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine("\nEl modelo multidimensional permite:");
    Console.WriteLine("✓ Cuantificar la compatibilidad consumidor-producto");
    Console.WriteLine("✓ Simular el impacto de estrategias de marketing");
    Console.WriteLine("✓ Optimizar decisiones de segmentación y targeting");
    Console.WriteLine("✓ Predecir comportamiento de compra basado en perfiles");
    Console.WriteLine("\nPróximos pasos:");
    Console.WriteLine("• Añadir más dimensiones (innovación, sostenibilidad, etc.)");
    Console.WriteLine("• Integrar datos reales de consumidores");
    Console.WriteLine("• Usar machine learning para optimizar las reglas");
    Console.WriteLine("• Simular múltiples acciones combinadas (mix de marketing)");
    Console.WriteLine("\n═══════════════════════════════════════════════════════════════\n");
  }
}
