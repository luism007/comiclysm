import { useState } from 'react'
import heroImg from './assets/hero.png'
import reactLogo from './assets/react.svg'
import viteLogo from './assets/vite.svg'
import './App.css'
import { useGetStoresQuery } from './features/stores/storesApi'

function App() {
  const {
    data: stores = [],
    isLoading,
    isFetching,
    isError,
    error,
    refetch,
  } = useGetStoresQuery();

  if (isLoading) {
    return <p> Loading Stores ... </p>
  }
  if (isError) {
    return (
      <div>
        <p> Unable to retrieve stores. </p>
        <pre>{JSON.stringify(error, null, 2)}</pre>
        <button onClick={()=> refetch()}> Try Again </button>
      </div>
    )
  }
  return (
    <main>
      <h1>Comiclysm</h1>
      <h2> Available Stores ({stores.length})</h2>
      <button 
      onClick={() => refetch()}
      disabled = {isFetching}  
        > { isFetching ? 'Refreshing ...' : 'Refresh Stores'}</button>
        {stores.map((store) => (
          <article key = {store.id}>
            <h3>{store.name}</h3>
            <p> {store.description} </p>
            <small> Store ID: {store.id} </small>
          </article>
        ))}
    </main>
  )
}

export default App
