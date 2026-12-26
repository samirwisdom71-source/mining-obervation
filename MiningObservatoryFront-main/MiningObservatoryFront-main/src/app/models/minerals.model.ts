export interface mineral {
    id: number
    name: string,
    nameEn?: string,
    description: string
    mineralsImage: string
    properties: Property[]
    industries: Industry[]
    createdDate?: any;
}

export interface Property {
    id: number
    title: string
    description: string
}

export interface Industry {
    id: number
    titel: string
    industryImage: string
}
