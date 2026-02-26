using System;

namespace ProyectoAlgebraLineal
{
	class Program
	{
		static void Main(string[] args)
		{
			bool continuar = true;
			while (continuar)
			{
				Console.Clear();
				// Título principal para el menu
				Console.WriteLine("   Resolucion de matrices (PASO A PASO)");

				// Menú de opciones para el usuario
				Console.WriteLine("1. Multiplicacion de Matrices");
				Console.WriteLine("2. Determinante por Sarrus 3x3");
				Console.WriteLine("3. Determinante por Laplace 3x3 y 4x4");
				Console.WriteLine("4. metodo de Cramer 3x3 y 4x4");
				Console.WriteLine("5. metodo de Gauss (4x4)");
				Console.WriteLine("6. ninguna opcion y ya me voy");
				Console.Write("\nescoje el metodo que gustes: ");

				string opcion = Console.ReadLine();

				// Switch para dirigir el flujo según la elección del usuario
				switch (opcion)
				{
					case "1": MultiplicarMatrices(); break;
					case "2": DeterminanteSarrus(); break;
					case "3": DeterminanteLaplace(); break;
					case "4": ResolverCramer(); break;
					case "5": ResolverGauss(); break;
					case "6": continuar = false; break;
					default: Console.WriteLine("Opción no válida."); break;
				}

				// Pausa para que el usuario pueda ver los resultados antes de limpiar la pantalla
				if (continuar)
				{
					Console.WriteLine("\noprime una tecla para salir ...");
					Console.ReadKey();
				}
			}
		}

		#region 1. multiplicacion de matris
		static void MultiplicarMatrices()
		{
			Console.WriteLine("\nmultiplicacion de matrices");
			// Pedimos dimensiones de las dos matrices
			Console.Write("Filas de A: "); int fA = int.Parse(Console.ReadLine());
			Console.Write("Columnas de A: "); int cA = int.Parse(Console.ReadLine());
			Console.Write("Filas de B: "); int fB = int.Parse(Console.ReadLine());
			Console.Write("Columnas de B: "); int cB = int.Parse(Console.ReadLine());

			// tenemos que aclarar que el número de columnas de A debe coincidir con las filas de B
			if (cA != fB)
			{
				Console.WriteLine(" para realizar este metodo tanto el número de columnas de A debe ser igual al de filas de B si no, NOOO SIRVE.");
				return;
			}

			// Lectura de los datos de cada matriz
			double[,] A = LeerMatriz(fA, cA, "A");
			double[,] B = LeerMatriz(fB, cB, "B");
			double[,] R = new double[fA, cB]; // La matriz resultante tendrá tamaño FilasA x ColumnasB

			Console.WriteLine("\nProcedimientos:");
			// este es un ciclo para recorre filas de A, columnas de B y realiza el producto punto
			for (int i = 0; i < fA; i++)
			{
				for (int j = 0; j < cB; j++)
				{
					double suma = 0;
					string operacion = "";
					for (int k = 0; k < cA; k++)
					{
						double prod = A[i, k] * B[k, j];
						suma += prod;
						// Guardamos la operación en texto para mostrar el "paso a paso"
						operacion += $"({A[i, k]} * {B[k, j]})" + (k < cA - 1 ? " + " : "");
					}
					R[i, j] = suma;
					Console.WriteLine($"R[{i},{j}] = {operacion} = {suma}");
				}
			}
			ImprimirMatriz(R, "resultado");
		}
		#endregion

		#region 2. sarrus (3x3)
		static void DeterminanteSarrus()
		{
			// Solo sirven en las matrices 3*3
			double[,] m = LeerMatriz(3, 3, "Matriz 3x3");
			CalcularSarrus(m, true);
		}

		static double CalcularSarrus(double[,] m, bool imprimir)
		{
			// multiplicaciones de las diagonales principales 
			double p1 = m[0, 0] * m[1, 1] * m[2, 2];
			double p2 = m[0, 1] * m[1, 2] * m[2, 0];
			double p3 = m[0, 2] * m[1, 0] * m[2, 1];

			// multiplicacion de las diagonales secundarias
			double s1 = m[2, 0] * m[1, 1] * m[0, 2];
			double s2 = m[2, 1] * m[1, 2] * m[0, 0];
			double s3 = m[2, 2] * m[1, 0] * m[0, 1];

			double sumaP = p1 + p2 + p3;
			double sumaS = s1 + s2 + s3;
			double det = sumaP - sumaS; // suma final 

			if (imprimir)
			{
				Console.WriteLine("\nProcedimiento COMPLETOS DE SARRUS:");
				Console.WriteLine($"{m[0, 0]}×{m[1, 1]}×{m[2, 2]} = {p1}");
				Console.WriteLine($"{m[0, 1]}×{m[1, 2]}×{m[2, 0]} = {p2}");
				Console.WriteLine($"{m[0, 2]}×{m[1, 0]}×{m[2, 1]} = {p3}");
				Console.WriteLine($"{m[2, 0]}×{m[1, 1]}×{m[0, 2]} = {s1}");
				Console.WriteLine($"{m[2, 1]}×{m[1, 2]}×{m[0, 0]} = {s2}");
				Console.WriteLine($"{m[2, 2]}×{m[1, 0]}×{m[0, 1]} = {s3}");
				Console.WriteLine($"Suma diagonal principal: {p1} + {p2} + {p3} = {sumaP}");
				Console.WriteLine($"Suma diagonal secundaria: {s1} + {s2} + {s3} = {sumaS}");
				Console.WriteLine($"Determinante = {sumaP} - {sumaS} = {det}");
			}
			return det;
		}
		#endregion

		#region 3. determinante por laplace
		static void DeterminanteLaplace()
		{
			Console.Write("cantidad (3 o 4): ");
			int n = int.Parse(Console.ReadLine());
			double[,] m = LeerMatriz(n, n, $"Matriz {n}x{n}");
			double det = EjecutarLaplace(m, n, true);
			Console.WriteLine($"\nDeterminante final: {det}");
		}

		// Método recursivo para calcular determinantes mediante cofactores
		static double EjecutarLaplace(double[,] m, int n, bool imprimir)
		{
			// Matriz 2x2 se resuelve multiplicando cruzado (ad - bc)
			if (n == 2) return (m[0, 0] * m[1, 1]) - (m[0, 1] * m[1, 0]);

			double det = 0;
			// Expandimos por la primera fila (fila 0) hay que darle un limite
			for (int j = 0; j < n; j++)
			{
				// Obtenemos la submatriz eliminando la fila 0 y la columna j actual
				double[,] sub = ObtenerSubmatriz(m, n, 0, j);
				// El signo se da según la posición (i+j)
				double signo = (j % 2 == 0) ? 1 : -1;
				// Si la matriz es 3x3, baja a 2x2; si es 4x4, baja a 3x3
				double detSub = (n == 3) ? EjecutarLaplace(sub, 2, false) : EjecutarLaplace(sub, 3, false);

				double termino = signo * m[0, j] * detSub;
				if (imprimir)
				{
					Console.WriteLine($"Paso: {signo}({m[0, j]}) * DetSubmatriz({n - 1}x{n - 1}) = {termino}");
				}
				det += termino;
			}
			return det;
		}
		#endregion

		#region 4. metodo de cramer
		static void ResolverCramer()
		{
			Console.Write("cantidad de incognitas que quieres 3 o 4: ");
			int n = int.Parse(Console.ReadLine());
			double[,] matrizA = LeerMatriz(n, n, "Matriz de Coeficientes (A)");
			double[] vectorB = new double[n];
			Console.WriteLine("Ingrese términos independientes o tambien conocidos como resultados (B):");
			for (int i = 0; i < n; i++) { Console.Write($"B[{i}]: "); vectorB[i] = double.Parse(Console.ReadLine()); }

			// Primero hallamos el determinante de la matriz de coeficientes
			double detG = EjecutarLaplace(matrizA, n, false);
			Console.WriteLine($"\nDeterminante General (D) = {detG}");

			// Si el determinante es 0, el sistema no tiene solución única
			// (Regla de Cramer)
			if (detG == 0) { Console.WriteLine("El sistema no tiene solución única."); return; }

			// Calculamos cada incógnita sustituyendo la columna i por el vector de resultados B
			for (int i = 0; i < n; i++)
			{
				double[,] tempM = SustituirColumna(matrizA, vectorB, n, i);
				double detI = EjecutarLaplace(tempM, n, false);
				Console.WriteLine($"D{i + 1} = {detI} -> X{i + 1} = {detI} / {detG} = {detI / detG}");
			}
		}
		#endregion

		#region 5. Gauss (4x4)
		static void ResolverGauss()
		{
			int n = 4;
			// Para Gauss usamos la matriz aumentada (4 coeficientes + 1 resultado = 5 columnas)
			double[,] m = LeerMatriz(n, n + 1, "Matriz con resultado (4x5)");

			// Eliminación hacia adelante (Triangulación)
			for (int i = 0; i < n; i++)
			{
				// Pivoteo: Si el elemento de la diagonal es 0, buscamos una fila abajo para intercambiar
				if (m[i, i] == 0)
				{
					for (int k = i + 1; k < n; k++)
					{
						if (m[k, i] != 0)
						{
							for (int col = 0; col <= n; col++)
							{
								double t = m[i, col]; m[i, col] = m[k, col]; m[k, col] = t;
							}
							Console.WriteLine($"Paso: Intercambio F{i} con F{k}");
							break;
						}
					}
				}

				// Hacemos ceros por debajo del pivote actual
				for (int k = i + 1; k < n; k++)
				{
					double factor = m[k, i] / m[i, i];
					Console.WriteLine($"Paso: F{k} = F{k} - ({factor:F2} * F{i})");
					for (int j = i; j <= n; j++)
					{
						m[k, j] -= factor * m[i, j];
					}
				}
			}

			// Sustitución hacia atrás 
			double[] sol = new double[n];
			for (int i = n - 1; i >= 0; i--)
			{
				double s = 0;
				// Sumamos los productos de las variables ya calculadas
				for (int j = i + 1; j < n; j++) s += m[i, j] * sol[j];
				// Despejamos la incógnita actual
				sol[i] = (m[i, n] - s) / m[i, i];
			}

			Console.WriteLine("\nResultados:");
			for (int i = 0; i < n; i++) Console.WriteLine($"X{i + 1} = {sol[i]}");
		}
		#endregion

		#region Auxiliares

		//  para capturar datos de la matriz desde teclado
		static double[,] LeerMatriz(int f, int c, string nombre)
		{
			double[,] m = new double[f, c];
			Console.WriteLine($"\n--- Ingreso: {nombre} ---");
			for (int i = 0; i < f; i++)
				for (int j = 0; j < c; j++)
				{
					Console.Write($"{nombre}[{i},{j}]: ");
					m[i, j] = double.Parse(Console.ReadLine());
				}
			return m;
		}

		// codigo para visualizar la matriz en formato de tabla
		static void ImprimirMatriz(double[,] m, string titulo)
		{
			Console.WriteLine($"\nMatriz {titulo}:");
			for (int i = 0; i < m.GetLength(0); i++)
			{
				for (int j = 0; j < m.GetLength(1); j++) Console.Write(m[i, j] + "\t");
				Console.WriteLine();
			}
		}

		// Crea una matriz más pequeña eliminando fila y columna (usado en Laplace)
		static double[,] ObtenerSubmatriz(double[,] m, int n, int fE, int cE)
		{
			double[,] sub = new double[n - 1, n - 1];
			int r = 0;
			for (int i = 0; i < n; i++)
			{
				if (i == fE) continue; // Si es la fila a eliminar, la saltamos
				int s = 0;
				for (int j = 0; j < n; j++)
				{
					if (j == cE) continue; // Si es la columna a eliminar, la saltamos
					sub[r, s] = m[i, j];
					s++;
				}
				r++;
			}
			return sub;
		}

		// Crea una copia de la matriz reemplazando una columna específica (usado en Cramer)
		static double[,] SustituirColumna(double[,] A, double[] B, int n, int col)
		{
			double[,] res = new double[n, n];
			for (int i = 0; i < n; i++)
				for (int j = 0; j < n; j++)
					res[i, j] = (j == col) ? B[i] : A[i, j];
			return res;
		}
		#endregion
	}
}
