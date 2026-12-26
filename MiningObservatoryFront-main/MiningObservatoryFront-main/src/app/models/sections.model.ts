export interface sectionDto {
    title: string
    description: string
    graph: Graph[]
    cards: Card[]
}

export interface Graph {
    title: string
    chartType: string
    rows?: any;
    grapRawData?: any;
    xCategory?: any
    dataSetDtos?: any
}


export interface Row {
    name: string
    value: string
}

export interface Card {
    mainTitle: string
    value: number
    subtitle: string
}
