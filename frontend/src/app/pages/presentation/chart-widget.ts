import { Component, ElementRef, OnDestroy, effect, input, output, viewChild } from '@angular/core';
import { Chart, registerables } from 'chart.js';
import { ChartType, ChartWidget } from '../../core/dashboard.service';

Chart.register(...registerables);

const PALETTE = ['#4f46e5', '#06b6d4', '#f59e0b', '#10b981', '#ef4444', '#8b5cf6', '#ec4899', '#84cc16'];
const TYPE_MAP: Record<ChartType, 'bar' | 'line' | 'pie' | 'doughnut'> = {
  barras: 'bar', linha: 'line', pizza: 'pie', rosca: 'doughnut',
};

export interface ChartPointClick {
  rotulo: string;
  valor: number;
}

/** Gráfico (Chart.js) desenhado a partir do que o agente pediu. Clicar em um ponto o seleciona. */
@Component({
  selector: 'app-chart-widget',
  template: `<div class="chart-box"><canvas #canvas></canvas></div>`,
})
export class ChartWidgetComponent implements OnDestroy {
  readonly widget = input.required<ChartWidget>();
  /** Rótulo atualmente selecionado neste gráfico (ou null). */
  readonly selectedLabel = input<string | null>(null);
  readonly pointClick = output<ChartPointClick>();

  private readonly canvas = viewChild.required<ElementRef<HTMLCanvasElement>>('canvas');
  private chart?: Chart;
  private builtFor = '';

  constructor() {
    effect(() => {
      const w = this.widget();
      const selected = this.selectedLabel();
      // Recria o gráfico quando muda o conteúdo; só recolore quando muda a seleção.
      const signature = JSON.stringify([w.tipo, w.rotulos, w.valores, w.unidade]);
      if (!this.chart || signature !== this.builtFor) {
        this.build(w);
        this.builtFor = signature;
      }
      this.paint(w, selected);
    });
  }

  ngOnDestroy() { this.chart?.destroy(); }

  private css(name: string): string {
    return getComputedStyle(document.documentElement).getPropertyValue(name).trim() || '#888';
  }

  private colors(w: ChartWidget, selected: string | null): string[] {
    const base = w.rotulos.map((_, i) => PALETTE[i % PALETTE.length]);
    const single = w.tipo === 'barras' || w.tipo === 'linha';
    // Barras/linha usam uma cor só; pizza/rosca uma por fatia. Com seleção, os demais pontos ficam esmaecidos.
    return w.rotulos.map((r, i) => {
      const c = single ? PALETTE[0] : base[i];
      return selected && r !== selected ? c + '55' : c;
    });
  }

  private build(w: ChartWidget) {
    this.chart?.destroy();
    const circular = w.tipo === 'pizza' || w.tipo === 'rosca';
    const text = this.css('--muted');
    const grid = this.css('--border');

    this.chart = new Chart(this.canvas().nativeElement, {
      type: TYPE_MAP[w.tipo],
      data: {
        labels: w.rotulos,
        datasets: [{
          label: w.unidade ?? w.titulo,
          data: w.valores,
          backgroundColor: this.colors(w, null),
          borderColor: w.tipo === 'linha' ? PALETTE[0] : undefined,
          borderWidth: w.tipo === 'linha' ? 2 : 0,
          tension: 0.3,
          pointRadius: w.tipo === 'linha' ? 5 : undefined,
          pointHoverRadius: w.tipo === 'linha' ? 8 : undefined,
          borderRadius: w.tipo === 'barras' ? 6 : 0,
        }],
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: { legend: { display: circular, labels: { color: text } } },
        scales: circular ? {} : {
          x: { ticks: { color: text }, grid: { display: false } },
          y: { ticks: { color: text }, grid: { color: grid }, beginAtZero: true },
        },
        onClick: (_evt, elements) => {
          if (!elements.length) return;
          const i = elements[0].index;
          this.pointClick.emit({ rotulo: w.rotulos[i], valor: w.valores[i] });
        },
        onHover: (evt, elements) => {
          const t = evt.native?.target as HTMLElement | undefined;
          if (t) t.style.cursor = elements.length ? 'pointer' : 'default';
        },
      },
    });
  }

  private paint(w: ChartWidget, selected: string | null) {
    if (!this.chart) return;
    const ds = this.chart.data.datasets[0];
    const colors = this.colors(w, selected);
    if (w.tipo === 'linha') {
      (ds as { pointBackgroundColor?: string[] }).pointBackgroundColor = colors;
      ds.backgroundColor = PALETTE[0] + '33';
    } else {
      ds.backgroundColor = colors;
    }
    this.chart.update('none');
  }
}
