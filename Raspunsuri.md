## Descrieți diferențele dintre iluminarea așa cum funcționează în lumea reală și modelul de iluminare utilizat de OpenGL.

În lumea reală lumina urmează legile fizicii: fotonii se reflectă și refractă de nenumărate ori, există refracții complexe prin materiale transparente, caustice, difuzie subsuprafață etc. O reprezentare fizic corectă (tracing complet al fotonilor) este foarte costisitoare din punct de vedere computațional.

OpenGL folosește aproximări matematice simple (de exemplu Phong sau Blinn–Phong). Aceste modele calculează iluminarea locală — contribuția directă a surselor de lumină asupra fiecărui vertex/pixel — și o descompun în componente ambient, diffuse și specular. Scopul este performanța în timp real: calculele sunt independente pentru fiecare primitiv și nu includ interacțiunile complexe dintre obiecte (reflexii multiple, refracții avansate, caustice etc.).

## Câte surse de lumină sunt suportate în implementarea curentă a OpenGL cu ajutorul framework-ului OpenTK?

În vechiul pipeline fixed‑function existau 8 surse predefinite (GL_LIGHT0 … GL_LIGHT7), limitare impusă de implementările hardware.

În OpenGL modern, bazat pe shadere, nu există o limită fixă la nivel API; numărul de surse este determinat de cum le implementezi în shadere și de resursele GPU. Pentru aplicații simple se folosesc frecvent 4–8 lumini; cu tehnici precum deferred rendering și light culling poți gestiona zeci sau sute de surse. Limitarea efectivă este dată de performanță și memorie.

## Definiți iluminarea de material și specificați unde și când este utilizată aceasta.

Iluminarea de material reprezintă proprietățile unei suprafețe care definesc modul în care aceasta răspunde la lumină.

Proprietăți tipice de material:

Ambient: câtă lumină ambientală reflectă materialul.
Diffuse: culoarea și intensitatea reflexiei difuze.
Specular: culoarea și intensitatea reflexiilor lucioase.
Shininess (sau gloss): cât de concentrat este highlight‑ul specular.
Emission: lumina emisă de material însuși.

Aceste proprietăți sunt folosite în shadere (vertex/fragment) pentru a calcula culoarea finală prin combinarea cu proprietățile surselor de lumină, de exemplu: finalColor = material * light. În practică ele permit diferențierea aspectului unor materiale precum metal, plastic, lemn etc.

### Cu o singură lumină

O singură sursă creează contraste puternice — o față bine iluminată și restul în umbre adânci (rămâne doar componenta ambient). Aspectul este mai dramatic, dar mai puțin realist. Avantajul major este eficiența.

### Cu lumini multiple (secundare)

Adăugarea de lumini secundare îmbunătățește realismul:

Fill light reduce umbrele dure.
Rim/back light conturează siluetele și separă obiectele de fundal.
Multiple surse dau volum și profunzime, făcând detaliile geometrice mai vizibile. Pot apărea și multiple highlight‑uri pe suprafețele lucioase.

### Efecte pe obiecte

Sfera capătă un volum tridimensional mai evident.
Suprafețele lucioase pot afișa highlight‑uri din direcții diferite.
Fețele unui cub devin vizibile cu gradații naturale ale luminozității.

### Dezavantaje

Creșterea numărului de lumini crește costul computațional (de obicei proporțional cu numărul de lumini pentru iluminarea directă). Este necesar tuning pentru a evita iluminarea excesivă; pentru scenarii cu multe lumini se folosesc tehnici avansate (deferred rendering, light culling).

### Exemplu practic

Un cub iluminat de o singură lumină va avea o față strălucitoare și restul întunecate. Cu trei lumini (key, fill, rim) toate fețele vor fi vizibile cu gradații realiste, oferind o percepție mai completă a formei.
